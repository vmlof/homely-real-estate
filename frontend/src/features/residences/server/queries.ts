import "server-only";
import { notFound } from "next/navigation";
import { fetchWithAuth } from "@/lib/auth/fetch";
import { AuthError } from "@/lib/api-errors";
import { residenceDetailSchema, residenceSchema } from "../schema";

export async function getResidences() {
  const data = await fetchWithAuth("/tenants/residences");
  return residenceSchema.array().parse(data);
}

export async function getResidenceDetail(id: string) {
  try {
    const body = await fetchWithAuth(
      `/tenants/residences/${encodeURIComponent(id)}`,
    );
    return residenceDetailSchema.parse(body);
  } catch (error) {
    if (error instanceof AuthError && error.status === 404) notFound();
    throw error;
  }
}
