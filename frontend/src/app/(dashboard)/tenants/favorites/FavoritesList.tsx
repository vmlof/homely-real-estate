"use client";

import { ChevronDown, Heart } from "lucide-react";
import Link from "next/link";
import { useState } from "react";
import ApplicationModal from "@/features/properties/components/details/ApplicationModal";
import { useFavorites } from "@/features/favorites/queries";
import { useToggleFavoriteMutation } from "@/features/favorites/mutations";
import type { Property } from "@/types";
import FavoriteCard from "./FavoriteCard";
import styles from "./favorites.module.css";

const sortOptions = [
  {
    label: "Newest listings",
    compare: (a: Property, b: Property) =>
      Date.parse(b.postedDate) - Date.parse(a.postedDate),
  },
  {
    label: "Lowest price",
    compare: (a: Property, b: Property) => a.pricePerMonth - b.pricePerMonth,
  },
  {
    label: "Highest price",
    compare: (a: Property, b: Property) => b.pricePerMonth - a.pricePerMonth,
  },
];

export default function FavoritesList() {
  const [sort, setSort] = useState(0);
  const [applicationId, setApplicationId] = useState<number>();
  const favoritesQuery = useFavorites();
  const {
    toggle,
    isPending: isRemoving,
    isError,
  } = useToggleFavoriteMutation();

  if (favoritesQuery.isInitializing || favoritesQuery.isLoading) {
    return <p role="status">Loading saved properties…</p>;
  }

  if (
    favoritesQuery.sessionError ||
    !favoritesQuery.isTenant ||
    !favoritesQuery.data
  ) {
    return (
      <p role="alert">Unable to load your saved properties. Please refresh.</p>
    );
  }

  const favorites = favoritesQuery.data.toSorted(sortOptions[sort].compare);
  const applicationProperty = favorites.find(({ id }) => id === applicationId);

  return (
    <section className={styles.page} aria-labelledby="favorites-title">
      <header className={styles.intro}>
        <div>
          <p className={styles.eyebrow}>Your selection</p>
          <h1 id="favorites-title">Favorite properties</h1>
          <p className={styles.lead}>
            Compare the properties you saved and apply to the ones that fit you
            best.
          </p>
        </div>
        <div className={styles.toolbar}>
          <p aria-live="polite">
            <strong>{favorites.length}</strong> saved{" "}
            {favorites.length === 1 ? "property" : "properties"}
          </p>
          {favorites.length >= 2 ? (
            <Link className={styles.primary} href="/tenants/favorites/compare">
              Compare favorites
            </Link>
          ) : (
            <button
              type="button"
              className={`${styles.secondary} opacity-60`}
              title="Save at least two properties to compare"
              disabled
            >
              Compare favorites
            </button>
          )}
          {favorites.length > 0 && (
            <div className={styles.sort}>
              <select
                aria-label="Sort favorites"
                value={sort}
                onChange={(event) => setSort(event.currentTarget.selectedIndex)}
              >
                {sortOptions.map(({ label }, index) => (
                  <option key={label} value={index}>
                    {label}
                  </option>
                ))}
              </select>
              <ChevronDown size={14} aria-hidden="true" />
            </div>
          )}
        </div>
      </header>

      {isError && (
        <p className={styles.feedback} role="alert">
          Unable to remove the favorite. Please try again.
        </p>
      )}

      {favorites.length ? (
        <ul className={styles.listings} aria-label="Saved properties">
          {favorites.map((property) => (
            <FavoriteCard
              key={property.id}
              property={property}
              isRemoving={isRemoving}
              onRemove={() =>
                toggle({ propertyId: property.id, isFavorite: false })
              }
              onApply={() => setApplicationId(property.id)}
            />
          ))}
        </ul>
      ) : (
        <div className={styles.empty}>
          <Heart size={24} aria-hidden="true" />
          <h2>No saved properties yet</h2>
          <p>Save properties from search to compare them here.</p>
          <Link className={styles.primary} href="/search">
            Search properties
          </Link>
        </div>
      )}

      {applicationProperty && (
        <ApplicationModal
          key={applicationProperty.id}
          onClose={() => setApplicationId(undefined)}
          property={applicationProperty}
        />
      )}
    </section>
  );
}
