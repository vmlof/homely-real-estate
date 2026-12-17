"use client";

import { SubmitEvent, useState } from "react";
import { useRouter } from "next/navigation";
import { ArrowRight, LoaderCircle } from "lucide-react";
import { PropertyTypeEnum } from "@/lib/constants";
import styles from "./landing.module.css";

const propertyTypeLabels: Record<PropertyTypeEnum, string> = {
  [PropertyTypeEnum.Rooms]: "Room",
  [PropertyTypeEnum.Tinyhouse]: "Tiny house",
  [PropertyTypeEnum.Apartment]: "Apartment",
  [PropertyTypeEnum.Villa]: "Villa",
  [PropertyTypeEnum.Townhouse]: "Townhouse",
  [PropertyTypeEnum.Cottage]: "Cottage",
};

export default function LocationSearch() {
  const router = useRouter();
  const [error, setError] = useState("");
  const [isSearching, setIsSearching] = useState(false);

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();

    if (isSearching) return;

    const form = new FormData(event.currentTarget);
    const location = String(form.get("location") ?? "").trim();
    const propertyType = String(form.get("propertyType") ?? "");

    if (!location) {
      setError("Enter a city or neighborhood to search.");
      return;
    }

    setError("");
    setIsSearching(true);
    try {
      const token = process.env.NEXT_PUBLIC_MAPBOX_ACCESS_TOKEN;
      const response = await fetch(
        `https://api.mapbox.com/geocoding/v5/mapbox.places/${encodeURIComponent(location)}.json?access_token=${token}&limit=1`,
      );
      if (!response.ok) throw new Error("Geocoding failed");

      const data = await response.json();
      const center = data.features?.[0]?.center;
      if (
        !Array.isArray(center) ||
        center.length !== 2 ||
        !center.every(Number.isFinite)
      ) {
        setError("Location not found. Try a different city or neighborhood.");
        return;
      }

      const params = new URLSearchParams({
        location,
        coordinates: center.join(","),
      });

      if (propertyType) params.set("propertyType", propertyType);
      router.push(`/search?${params}`);
    } catch {
      setError("Unable to search right now. Please try again.");
    } finally {
      setIsSearching(false);
    }
  }

  return (
    <form onSubmit={handleSubmit} className={styles.searchForm}>
      <div className={styles.searchFields}>
        <label className="sr-only" htmlFor="landing-location">
          City or neighborhood
        </label>
        <input
          id="landing-location"
          name="location"
          placeholder="City or neighborhood"
          required
        />
        <label className="sr-only" htmlFor="landing-property-type">
          Property type
        </label>
        <select id="landing-property-type" name="propertyType" defaultValue="">
          <option value="">Any property type</option>
          {Object.entries(propertyTypeLabels).map(([type, label]) => (
            <option key={type} value={type}>
              {label}
            </option>
          ))}
        </select>
        <button
          type="submit"
          disabled={isSearching}
          aria-label={isSearching ? "Searching…" : "Search rentals"}
        >
          {isSearching ? (
            <LoaderCircle size={19} className={styles.searchSpinner} />
          ) : (
            <ArrowRight size={19} />
          )}
        </button>
      </div>
      {error && (
        <p className={styles.searchError} role="alert">
          {error}
        </p>
      )}
    </form>
  );
}
