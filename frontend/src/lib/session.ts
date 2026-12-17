import { cookies } from "next/headers";
import {
  createStoredSession,
  isValidSessionId,
  LockedSession,
  readStoredSession,
  removeStoredSession,
  StoredSession,
  withSessionLock,
} from "./session-store";
import { Role, TokenSet } from "./auth/auth-types";
import { redirect } from "next/navigation";
import { roleHome } from "./navigation";
import { AuthError } from "./api-errors";
import { sendAuthRequest } from "./auth/requests";
import { verifyAccessToken } from "./auth/access-token";

const SESSION_COOKIE = "homely_session";
const DEPRECATED_SESSION_COOKIES = [
  "homely_access_token",
  "homely_refresh_token",
] as const;

const RATE_LIMIT_BACKOFF_MS = 60_000;
const DEFAULT_BACKOFF_MS = 10_000;

export async function createSession(tokens: TokenSet): Promise<void> {
  const { id, session } = await createStoredSession(tokens);
  const cookieStore = await cookies();

  cookieStore.set(SESSION_COOKIE, id, {
    httpOnly: true,
    secure: process.env.NODE_ENV === "production",
    sameSite: "lax",
    path: "/",
    expires: new Date(session.expiresAt),
  });

  deleteDeprecatedSessionCookies(cookieStore);
}

export async function getSession(
  rejectedAccessToken?: string,
): Promise<StoredSession | null> {
  const id = await readSessionIdFromCookie();

  if (!id) {
    return null;
  }

  return withSessionLock(id, async (lock) => {
    const session = await readStoredSession(id);
    if (!session || session.logoutPending) {
      return null;
    }

    const tokenWasRejected = rejectedAccessToken === session.accessToken;
    if (!tokenWasRejected && isSessionActive(session)) {
      return session;
    }

    assertNotInBackoff(session);

    return renewSession(id, session, lock, tokenWasRejected);
  });
}

export async function requireUser(role?: Role) {
  const session = await getSession();
  if (!session) {
    redirect("/login");
  }

  if (role && session.user.role !== role) {
    redirect(roleHome[session.user.role]);
  }

  return session.user;
}

export async function hasPendingLogout(): Promise<boolean> {
  const id = await readSessionIdFromCookie();
  if (!id) {
    return false;
  }

  const session = await readStoredSession(id);
  return Boolean(session?.logoutPending);
}

export async function destroySession(): Promise<void> {
  const id = await readSessionIdFromCookie();

  if (id) {
    await withSessionLock(id, async ({ write, remove }) => {
      const session = await readStoredSession(id);
      if (!session) {
        return;
      }

      await write({
        ...session,
        accessToken: "",
        accessExpiresAt: 0,
        logoutPending: true,
      });

      const response = await sendAuthRequest({
        operation: "logout",
        refreshToken: session.refreshToken,
      });

      if (response.status !== 204) {
        throw new AuthError(
          502,
          "The service did not confirm the logout. Please try again.",
        );
      }

      await remove();
    });
  }

  await clearAllSessionCookies();
}


function isSessionActive(session: StoredSession): boolean {
  const hasValidRole = Object.values(Role).includes(session.user.role);
  return hasValidRole && session.accessExpiresAt > Date.now();
}

function assertNotInBackoff(session: StoredSession): void {
  if (session.retryAfter && session.retryAfter > Date.now()) {
    throw new AuthError(
      session.lastError?.status ?? 503,
      session.lastError?.message ?? "Try again in a few moments.",
    );
  }
}

async function renewSession(
  id: string,
  session: StoredSession,
  lock: LockedSession,
  tokenWasRejected: boolean,
): Promise<StoredSession | null> {
  let tokens: TokenSet;

  try {
    const response = await sendAuthRequest({
      operation: "refresh-token",
      refreshToken: session.refreshToken,
    });
    tokens = await verifyAccessToken(response);
  } catch (error) {
    return handleRefreshFailure(id, session, lock, tokenWasRejected, error);
  }

  if (tokens.user.id !== session.user.id) {
    await lock.remove();
    return null;
  }

  const updatedSession: StoredSession = {
    ...tokens,
    expiresAt: session.expiresAt,
  };
  await lock.write(updatedSession);

  return updatedSession.expiresAt > Date.now() ? updatedSession : null;
}

async function handleRefreshFailure(
  id: string,
  session: StoredSession,
  lock: LockedSession,
  tokenWasRejected: boolean,
  error: unknown,
): Promise<null> {
  if (error instanceof AuthError && error.status === 401) {
    await removeStoredSession(id);
    return null;
  }

  const failure =
    error instanceof AuthError
      ? error
      : new AuthError(503, "Service unavailable. Please try again.");

  const retryDelayMs =
    failure.status === 429 ? RATE_LIMIT_BACKOFF_MS : DEFAULT_BACKOFF_MS;

  await lock.write({
    ...session,
    accessExpiresAt: tokenWasRejected ? 0 : session.accessExpiresAt,
    retryAfter: Date.now() + retryDelayMs,
    lastError: { status: failure.status, message: failure.message },
  });

  throw failure;
}


type CookieStore = Awaited<ReturnType<typeof cookies>>;

async function readSessionIdFromCookie(): Promise<string | undefined> {
  const cookieStore = await cookies();
  const id = cookieStore.get(SESSION_COOKIE)?.value;
  return id && isValidSessionId(id) ? id : undefined;
}

async function clearAllSessionCookies(): Promise<void> {
  const cookieStore = await cookies();
  cookieStore.delete(SESSION_COOKIE);
  deleteDeprecatedSessionCookies(cookieStore);
}

function deleteDeprecatedSessionCookies(cookieStore: CookieStore): void {
  for (const name of DEPRECATED_SESSION_COOKIES) {
    cookieStore.delete(name);
  }
}
