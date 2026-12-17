import "server-only";
import { fetchWithAuth } from "@/lib/auth/fetch";
import type { FavoriteProperty } from "@/types";

export async function getFavorites() {
  const response =
    await fetchWithAuth<FavoriteProperty[]>("/tenants/favorites");

  return response;
}
