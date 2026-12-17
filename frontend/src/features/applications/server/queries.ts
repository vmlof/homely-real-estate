import "server-only";
import { fetchWithAuth } from "@/lib/auth/fetch";
import { managerApplicationSchema, tenantApplicationSchema } from "../schema";

export async function getTenantApplications() {
  const body = await fetchWithAuth<unknown>("/tenants/applications");
  return tenantApplicationSchema.array().parse(body);
}

export async function getManagerApplications() {
  const body = await fetchWithAuth<unknown>("/managers/applications");
  return managerApplicationSchema.array().parse(body);
}
