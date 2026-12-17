import type { SessionUser } from "@/lib/auth/auth-types";

export const publicScope = ["public"] as const;
export const privateRootKey = ["private"] as const;

export const privateScope = (user?: SessionUser | null) =>
  [...privateRootKey, user?.id ?? "anonymous", user?.role ?? "none"] as const;
