import { cleanParams } from "@/lib/utils";
import type { FiltersState } from "@/state";

export function buildSearchHref(pathname: string, filters: FiltersState) {
  const searchParams = new URLSearchParams();

  for (const [key, value] of Object.entries(cleanParams(filters))) {
    searchParams.set(
      key,
      Array.isArray(value) ? value.join(",") : value.toString(),
    );
  }

  return `${pathname}?${searchParams.toString()}`;
}

type FilterValue = string | string[] | (number | null)[] | null;

export function parseSearchFilters(
  searchParams: Pick<URLSearchParams, "entries">,
) {
  const initialFilters: Record<string, FilterValue> = {};

  for (const [key, value] of searchParams.entries()) {
    if (key === "priceRange" || key === "squareFeet") {
      initialFilters[key] = value
        .split(",")
        .map((v) => (v === "" ? null : Number(v)));
    } else if (key === "coordinates") {
      initialFilters[key] = value.split(",").map(Number);
    } else if (key === "amenities") {
      initialFilters[key] = value.split(",").filter(Boolean);
    } else {
      initialFilters[key] = value === "any" ? null : value;
    }
  }

  return cleanParams(initialFilters);
}
