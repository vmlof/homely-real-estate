import type { SessionUser } from "@/lib/auth/auth-types";
import { privateScope } from "@/lib/query/query-keys";

export const managerInsightKeys = {
  portfolio: (user: SessionUser) =>
    [...privateScope(user), "portfolio"] as const,
  listingHealth: (user: SessionUser) =>
    [...privateScope(user), "listing-health"] as const,
};
