import "server-only";
import { fetchWithAuth } from "@/lib/auth/fetch";
import {
  listingHealthSchema,
  portfolioOverviewSchema,
  type UpdatePropertyPricePayload,
} from "../types";

export async function getPortfolioOverview() {
  return portfolioOverviewSchema.parse(
    await fetchWithAuth<unknown>("/managers/portfolio"),
  );
}

export async function getListingHealth() {
  return listingHealthSchema.parse(
    await fetchWithAuth<unknown>("/managers/listing-health"),
  );
}

export async function updatePropertyPrice(
  id: number,
  payload: UpdatePropertyPricePayload,
) {
  await fetchWithAuth<void>(`/managers/properties/${id}/price`, {
    method: "PATCH",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(payload),
  });
}
