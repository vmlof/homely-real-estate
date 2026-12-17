"use client";

import { queryOptions } from "@tanstack/react-query";
import type { SessionUser } from "@/lib/auth/auth-types";
import { ApiError } from "@/lib/http/api-error";
import { clientGet } from "@/lib/http/client-fetch";
import { managerInsightKeys } from "./keys";
import type { ListingHealthItem, PortfolioOverviewResponse } from "./types";

async function getInsights<T>(
  url: `/api/managers/${string}`,
  user: SessionUser,
  signal: AbortSignal,
) {
  const result = await clientGet<{ accountId: string; data: T }>(url, signal);
  if (result.accountId !== user.id)
    throw new ApiError(403, "The session changed.");
  return result.data;
}

export function portfolioOverviewOptions(user: SessionUser) {
  return queryOptions({
    queryKey: managerInsightKeys.portfolio(user),
    queryFn: ({ signal }) =>
      getInsights<PortfolioOverviewResponse>(
        "/api/managers/portfolio",
        user,
        signal,
      ),
  });
}

export function listingHealthOptions(user: SessionUser) {
  return queryOptions({
    queryKey: managerInsightKeys.listingHealth(user),
    queryFn: ({ signal }) =>
      getInsights<ListingHealthItem[]>(
        "/api/managers/listing-health",
        user,
        signal,
      ),
  });
}
