import type { SessionUser } from "@/lib/auth/auth-types";
import { privateScope } from "@/lib/query/query-keys";

export const managerApplicationsKey = (user: SessionUser) =>
  [...privateScope(user), "applications", "list"] as const;

export const tenantApplicationsKey = (user: SessionUser) =>
  [...privateScope(user), "applications", "list"] as const;
