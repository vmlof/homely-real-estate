import "server-only";

import { fetchWithAuth } from "@/lib/auth/fetch";
import { tenantReviewListItemSchema, type TenantReview } from "../schema";

export async function getTenantReviews(): Promise<TenantReview[]> {
  const response = await fetchWithAuth<unknown>("/tenants/reviews");

  return tenantReviewListItemSchema
    .array()
    .parse(response)
    .map(({ review, ...item }) => ({ ...review, ...item }));
}
