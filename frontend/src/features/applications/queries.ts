"use client";

import { queryOptions } from "@tanstack/react-query";
import type { SessionUser } from "@/lib/auth/auth-types";
import { ApiError } from "@/lib/http/api-error";
import { clientGet } from "@/lib/http/client-fetch";
import { managerApplicationsKey, tenantApplicationsKey } from "./keys";
import type { ManagerApplication, TenantApplication } from "./schema";

export function managerApplicationsOptions(user: SessionUser) {
  return applicationListOptions<ManagerApplication>(
    user,
    managerApplicationsKey(user),
    "/api/managers/applications",
  );
}

export function tenantApplicationsOptions(user: SessionUser) {
  return applicationListOptions<TenantApplication>(
    user,
    tenantApplicationsKey(user),
    "/api/tenants/applications",
  );
}

function applicationListOptions<T>(
  user: SessionUser,
  queryKey: ReturnType<typeof managerApplicationsKey>,
  url: "/api/managers/applications" | "/api/tenants/applications",
) {
  return queryOptions({
    queryKey,
    queryFn: async ({ signal }) => {
      const { accountId, applications } = await clientGet<{
        accountId: string;
        applications: T[];
      }>(url, signal);

      if (accountId !== user.id) {
        throw new ApiError(403, "The session changed.");
      }

      return applications;
    },
  });
}
