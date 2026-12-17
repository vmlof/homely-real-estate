import "server-only";
import { TokenSet } from "./auth/auth-types";
import { Redis } from "@upstash/redis";
import { createHash, randomBytes } from "node:crypto";
import { AuthError } from "./api-errors";

export interface StoredSession extends TokenSet {
  expiresAt: number;
  logoutPending?: boolean;
  retryAfter?: number;
  lastError?: { status: number; message: string };
}

export interface LockedSession {
  write: (session: StoredSession) => Promise<void>;
  remove: () => Promise<void>;
}

const SESSION_ID_PATTERN = /^[a-f0-9]{64}$/;
const SESSION_ID_BYTES = 32;
const LOCK_TOKEN_BYTES = 16;
const LOCK_TTL_MS = 30_000;
const LOCK_ACQUIRE_TIMEOUT_MS = 15_000;
const LOCK_POLL_INTERVAL_MS = 50;

const MUTATE_LOCKED_SESSION_SCRIPT = `
  if redis.call("GET", KEYS[1]) ~= ARGV[1] then
    return 0
  end

  if ARGV[2] == "write" then
    redis.call("SET", KEYS[2], ARGV[3], "PXAT", ARGV[4])
  else
    redis.call("DEL", KEYS[2])
  end

  return 1
`;

const RELEASE_LOCK_SCRIPT = `
  if redis.call("GET", KEYS[1]) == ARGV[1] then
    return redis.call("DEL", KEYS[1])
  else
    return 0
  end
`;

const redis = Redis.fromEnv();


export async function createStoredSession(tokens: TokenSet) {
  const id = randomBytes(SESSION_ID_BYTES).toString("hex");
  const session: StoredSession = {
    ...tokens,
    expiresAt: tokens.refreshExpiresAt,
  };

  await writeStoredSession(id, session);
  return { id, session };
}

export async function readStoredSession(
  id: string,
): Promise<StoredSession | null> {
  if (!isValidSessionId(id)) {
    return null;
  }

  const session = await redis.get<StoredSession>(buildSessionKey(id));
  if (!session || session.expiresAt <= Date.now()) {
    return null;
  }

  return session;
}

async function writeStoredSession(
  id: string,
  session: StoredSession,
): Promise<void> {
  assertValidSessionId(id);

  if (session.expiresAt <= Date.now()) {
    await removeStoredSession(id);
    return;
  }

  await redis.set(buildSessionKey(id), session, {
    pxat: session.expiresAt,
  });
}

export async function removeStoredSession(id: string): Promise<void> {
  if (isValidSessionId(id)) {
    await redis.del(buildSessionKey(id));
  }
}


export async function withSessionLock<T>(
  id: string,
  operation: (session: LockedSession) => Promise<T>,
): Promise<T> {
  assertValidSessionId(id);

  const lockKey = buildLockKey(id);
  const storedKey = buildSessionKey(id);
  const lockToken = randomBytes(LOCK_TOKEN_BYTES).toString("hex");

  await acquireLock(lockKey, lockToken);

  const mutateSession = async (session?: StoredSession): Promise<void> => {
    const args =
      session && session.expiresAt > Date.now()
        ? [lockToken, "write", JSON.stringify(session), session.expiresAt]
        : [lockToken, "remove"];

    const applied = await redis.eval(
      MUTATE_LOCKED_SESSION_SCRIPT,
      [lockKey, storedKey],
      args,
    );

    if (applied !== 1) {
      throw new AuthError(503, "Session lock expired. Please try again.");
    }
  };

  try {
    return await operation({
      write: (session) => mutateSession(session),
      remove: () => mutateSession(),
    });
  } finally {
    await releaseLock(lockKey, lockToken);
  }
}


async function acquireLock(lockKey: string, lockToken: string): Promise<void> {
  const deadline = Date.now() + LOCK_ACQUIRE_TIMEOUT_MS;

  while (true) {
    const acquired = await redis.set(lockKey, lockToken, {
      nx: true,
      px: LOCK_TTL_MS,
    });

    if (acquired === "OK") {
      return;
    }

    if (Date.now() >= deadline) {
      throw new AuthError(
        503,
        "Session busy. Please try again or enter a new session.",
      );
    }

    await sleep(LOCK_POLL_INTERVAL_MS);
  }
}

async function releaseLock(lockKey: string, lockToken: string): Promise<void> {
  await redis.eval(RELEASE_LOCK_SCRIPT, [lockKey], [lockToken]);
}

function assertValidSessionId(id: string): void {
  if (!isValidSessionId(id)) {
    throw new AuthError(401, "Invalid session.");
  }
}

export function isValidSessionId(id: string): boolean {
  return SESSION_ID_PATTERN.test(id);
}

function buildSessionKey(id: string): string {
  return `session:${hashId(id)}`;
}

function buildLockKey(id: string): string {
  return `session:lock:${hashId(id)}`;
}

function hashId(id: string): string {
  return createHash("sha256").update(id).digest("hex");
}

function sleep(ms: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, ms));
}
