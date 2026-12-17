import "server-only";

import { AuthError } from "@/lib/api-errors";
import { fetchWithAuth } from "@/lib/auth/fetch";
import { expensesSchema } from "../schema";

export async function getExpenses(requestedLeaseId?: string | string[]) {
  const endpoint = "/tenants/expenses";
  const leaseId = Array.isArray(requestedLeaseId)
    ? requestedLeaseId[0]
    : requestedLeaseId;

  if (leaseId !== undefined) {
    const params = new URLSearchParams({ leaseId });
    try {
      return expensesSchema.parse(await fetchWithAuth(`${endpoint}?${params}`));
    } catch (error) {
      if (!(error instanceof AuthError) || error.status !== 400) throw error;
    }
  }

  return expensesSchema.parse(await fetchWithAuth(endpoint));
}
