import type { SessionUser } from "@/lib/auth/auth-types";
import { privateScope } from "@/lib/query/query-keys";

export const settingsKey = (user: SessionUser) =>
  [...privateScope(user), "profile", "settings"] as const;
