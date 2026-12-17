import "server-only";
import { fetchWithAuth } from "@/lib/auth/fetch";
import { Property } from "@/types";

export async function getManagerProperties() {
  const response = await fetchWithAuth<Property[]>("/managers/properties");
  return response;
}
