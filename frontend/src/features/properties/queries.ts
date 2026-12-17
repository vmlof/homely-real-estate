"use client";

import { queryOptions, useQuery } from "@tanstack/react-query";
import { useSession } from "@/features/auth/queries";
import { Role } from "@/lib/auth/auth-types";
import { clientGet } from "@/lib/http/client-fetch";
import { privateScope, publicScope } from "@/lib/query/query-keys";
import { cleanParams } from "@/lib/utils";
import type { FiltersState } from "@/state";
import type { Property } from "@/types";
import { propertyReviewsSchema } from "./reviews-schema";

type PropertyFilters = Partial<FiltersState> & { favoriteIds?: number[] };

function normalizeFilters(filters: PropertyFilters): Record<string, unknown> {
  return cleanParams({
    location: filters.location,
    priceMin: filters.priceRange?.[0],
    priceMax: filters.priceRange?.[1],
    beds: filters.beds,
    baths: filters.baths,
    propertyType: filters.propertyType,
    squareFeetMin: filters.squareFeet?.[0],
    squareFeetMax: filters.squareFeet?.[1],
    availableFrom: filters.availableFrom,
    favoriteIds: filters.favoriteIds?.toSorted((a, b) => a - b).join(","),
    latitude: filters.coordinates?.[1],
    longitude: filters.coordinates?.[0],
    amenities: filters.amenities?.length
      ? filters.amenities.toSorted()
      : undefined,
  });
}

function propertiesUrl(filters: Record<string, unknown>): `/api/${string}` {
  const params = new URLSearchParams();

  for (const [name, value] of Object.entries(filters)) {
    if (Array.isArray(value)) {
      for (const item of value) params.append(name, String(item));
    } else {
      params.set(name, String(value));
    }
  }

  return params.size ? `/api/properties?${params}` : "/api/properties";
}

const propertiesScope = [...publicScope, "properties"] as const;

export const propertyKeys = {
  lists: () => [...propertiesScope, "list"] as const,
  list: (filters: Record<string, unknown>) =>
    [...propertyKeys.lists(), filters] as const,
  details: () => [...propertiesScope, "detail"] as const,
  detail: (id: string) => [...propertyKeys.details(), id] as const,
  reviews: (id: number) => [...propertiesScope, "reviews", id] as const,
};

function propertyListOptions(filters: PropertyFilters) {
  const normalized = normalizeFilters(filters);

  return queryOptions({
    queryKey: propertyKeys.list(normalized),
    queryFn: ({ signal }) =>
      clientGet<{ properties: Property[] }>(propertiesUrl(normalized), signal),
  });
}

function propertyDetailOptions(id: string) {
  return queryOptions({
    queryKey: propertyKeys.detail(id),
    queryFn: ({ signal }) =>
      clientGet<Property>(`/api/properties/${encodeURIComponent(id)}`, signal),
  });
}

export function useProperties(filters: PropertyFilters) {
  return useQuery(propertyListOptions(filters));
}

export function useProperty(id: string) {
  return useQuery(propertyDetailOptions(id));
}

export function useManagedProperty(id: string) {
  const { data: session } = useSession();
  return useQuery({
    queryKey: [...privateScope(session?.user), "properties", "detail", id],
    queryFn: ({ signal }) =>
      clientGet<Property>(
        `/api/managers/properties/${encodeURIComponent(id)}`,
        signal,
      ),
    enabled: session?.user?.role === Role.Manager,
  });
}

export function usePropertyReviews(id: number) {
  return useQuery({
    queryKey: propertyKeys.reviews(id),
    queryFn: async ({ signal }) =>
      propertyReviewsSchema.parse(
        await clientGet<unknown>(`/api/properties/${id}/reviews`, signal),
      ),
  });
}
