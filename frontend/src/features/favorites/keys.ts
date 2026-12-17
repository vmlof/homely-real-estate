import type { SessionUser } from "@/lib/auth/auth-types";
import { privateScope } from "@/lib/query/query-keys";

export const favoriteKeys = {
  all: (user?: SessionUser | null) =>
    [...privateScope(user), "favorites"] as const,
};
