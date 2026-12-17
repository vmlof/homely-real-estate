import type { SessionUser } from "@/lib/auth/auth-types";

export interface SessionPayload {
  user: SessionUser | null;
}

export const sessionKey = ["session"] as const;
