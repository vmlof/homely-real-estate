import Link from "next/link";
import { motion, useReducedMotion } from "framer-motion";
import PropertyFavoriteButton from "@/components/property-favorite-button";
import { useFavorites } from "@/features/favorites/queries";
import { useToggleFavoriteMutation } from "@/features/favorites/mutations";
import PropertyThumbnail from "@/features/manager/components/property-thumbnail";
import type { Property } from "@/types";
import styles from "@/app/(nondashboard)/search/search-page.module.css";

export const sorters = {
  recommended: undefined,
  priceAsc: (a: Property, b: Property) => a.pricePerMonth - b.pricePerMonth,
  priceDesc: (a: Property, b: Property) => b.pricePerMonth - a.pricePerMonth,
  rating: (a: Property, b: Property) =>
    (b.averageRating ?? -1) - (a.averageRating ?? -1),
  area: (a: Property, b: Property) => b.squareFeet - a.squareFeet,
  newest: (a: Property, b: Property) =>
    Date.parse(b.postedDate) - Date.parse(a.postedDate),
};

const currencyFormatter = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
  maximumFractionDigits: 0,
});

interface ListingsProps {
  properties?: Property[];
  isLoading: boolean;
  isError: boolean;
  viewMode: "grid" | "list";
  activeId: number | null;
  onHighlight: (id: number | null) => void;
}

export default function Listings({
  properties,
  isLoading,
  isError,
  viewMode,
  activeId,
  onHighlight,
}: ListingsProps) {
  const {
    data: favorites,
    isTenant,
    isFetching: isFetchingFavorites,
    isError: favoritesUnavailable,
  } = useFavorites();

  const {
    toggle,
    isPending: isSavingFavorite,
    isError: favoriteSaveFailed,
  } = useToggleFavoriteMutation();

  const favoriteIds = new Set(favorites?.map(({ id }) => id));

  const favoriteDisabled =
    !favorites ||
    isFetchingFavorites ||
    isSavingFavorite ||
    favoritesUnavailable;

  const reduceMotion = useReducedMotion();

  return (
    <>
      {isLoading && (
        <p className={styles.status} role="status">
          Loading properties…
        </p>
      )}
      {isError && (
        <p className={styles.status} role="alert">
          Unable to load properties. Please try again.
        </p>
      )}
      {!isLoading && !isError && properties?.length === 0 && (
        <p className={styles.status}>No properties match your search.</p>
      )}
      {isTenant && (favoritesUnavailable || favoriteSaveFailed) && (
        <p role="alert" className={styles.alert}>
          {favoritesUnavailable
            ? "Unable to load favorites. Refresh to try again."
            : "Unable to update favorites. Please try again."}
        </p>
      )}
      {!isError && (
        <div className={styles.listings} data-view={viewMode}>
          {properties?.map((property) => {
            const isFavorite = favoriteIds.has(property.id);
            return (
              <motion.article
                key={property.id}
                data-property-id={property.id}
                data-active={activeId === property.id}
                onMouseEnter={() => onHighlight(property.id)}
                onMouseLeave={() => onHighlight(null)}
                onFocus={() => onHighlight(property.id)}
                onBlur={(event) => {
                  if (!event.currentTarget.contains(event.relatedTarget))
                    onHighlight(null);
                }}
                layout={!reduceMotion}
                transition={{ duration: 0.28 }}
                className={styles.card}
              >
                <motion.div layout={!reduceMotion} className={styles.media}>
                  <PropertyThumbnail
                    src={property.photoUrls?.[0]}
                    sizes="(max-width: 600px) 100vw, 400px"
                  />
                  {(property.isPetsAllowed || property.isParkingIncluded) && (
                    <div className={styles.tags}>
                      {property.isPetsAllowed && <span>Pets allowed</span>}
                      {property.isParkingIncluded && (
                        <span>Parking included</span>
                      )}
                    </div>
                  )}
                </motion.div>
                {isTenant && (
                  <PropertyFavoriteButton
                    isFavorite={isFavorite}
                    disabled={favoriteDisabled}
                    className={styles.favorite}
                    iconClassName="size-4"
                    onClick={() =>
                      toggle({
                        propertyId: property.id,
                        isFavorite: !isFavorite,
                      })
                    }
                  />
                )}
                <motion.div
                  layout={reduceMotion ? false : "position"}
                  className={styles.cardBody}
                >
                  <div className={styles.cardTitle}>
                    <h3>
                      <Link href={`/search/${property.id}`} scroll={false}>
                        {property.name}
                      </Link>
                    </h3>
                    <p>
                      {currencyFormatter.format(property.pricePerMonth)}{" "}
                      <span>/mo</span>
                    </p>
                  </div>
                  <p className={styles.address}>
                    {property.location.address}, {property.location.city}
                  </p>
                  {property.averageRating !== null && (
                    <p className={styles.rating}>
                      <strong>{property.averageRating.toFixed(1)}</strong>
                      {property.numberOfReviews !== null &&
                        ` · ${property.numberOfReviews} ${property.numberOfReviews === 1 ? "review" : "reviews"}`}
                    </p>
                  )}
                  <ul className={styles.facts}>
                    <li>
                      {property.beds} {property.beds === 1 ? "bed" : "beds"}
                    </li>
                    <li>
                      {property.baths} {property.baths === 1 ? "bath" : "baths"}
                    </li>
                    <li>{property.squareFeet.toLocaleString("en-US")} ft²</li>
                  </ul>
                </motion.div>
              </motion.article>
            );
          })}
        </div>
      )}
    </>
  );
}
