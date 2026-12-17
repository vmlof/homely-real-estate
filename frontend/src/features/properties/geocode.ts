import "server-only";

import { z } from "zod";
import type { CreatePropertyFormData } from "./schema";

type Address = Pick<
  CreatePropertyFormData,
  "address" | "city" | "state" | "country" | "postalCode"
>;

const coordinate = (min: number, max: number) =>
  z.string().trim().min(1).transform(Number).pipe(z.number().min(min).max(max));

const geocodeResponseSchema = z.array(
  z.object({
    lat: coordinate(-90, 90),
    lon: coordinate(-180, 180),
  }),
);

let nextRequestAt = 0;

export async function geocodePropertyAddress(address: Address) {
  const endpoint = process.env.PROPERTY_GEOCODING_URL;
  const userAgent = process.env.PROPERTY_GEOCODING_USER_AGENT;
  if (!endpoint || !userAgent) throw new Error("Geocoding is unavailable.");

  const url = new URL(endpoint);
  url.search = new URLSearchParams({
    street: address.address,
    city: address.city,
    state: address.state,
    country: address.country,
    postalcode: address.postalCode,
    format: "jsonv2",
    limit: "1",
  }).toString();

  const now = performance.now();
  if (now < nextRequestAt) throw new Error("Geocoding is busy.");
  nextRequestAt = now + 1_000;

  const response = await fetch(url, {
    headers: { Accept: "application/json", "User-Agent": userAgent },
    cache: "no-store",
    signal: AbortSignal.timeout(10_000),
  });
  if (!response.ok) throw new Error("Geocoding is unavailable.");

  const [match] = geocodeResponseSchema.parse(await response.json());
  return match ? { latitude: match.lat, longitude: match.lon } : null;
}
