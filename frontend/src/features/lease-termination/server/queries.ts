import "server-only";

import { fetchWithAuth } from "@/lib/auth/fetch";
import { managerTerminationSchema, tenantTerminationSchema } from "../schemas";

export async function getTenantTerminationRequests(leaseId: number) {
  const data = await fetchWithAuth(
    `/tenants/leases/${leaseId}/termination-requests`,
  );
  return tenantTerminationSchema.parse(data);
}

export async function getManagerTerminationRequests() {
  const data = await fetchWithAuth("/managers/lease-termination-requests");
  return managerTerminationSchema.parse(data);
}
