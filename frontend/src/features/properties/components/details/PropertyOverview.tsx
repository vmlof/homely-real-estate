import { propertyTypeLabels } from "@/lib/constants";
import type { Property } from "@/types";
import type { PropertyReviews } from "../../reviews-schema";
import styles from "./listing.module.css";

export const rentFormat = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
  minimumFractionDigits: 0,
  maximumFractionDigits: 2,
});

interface PropertyOverviewProps {
  property: Property;
  rent: number;
  reviewSummary?: PropertyReviews["summary"];
}

export default function PropertyOverview({
  property,
  rent,
  reviewSummary,
}: PropertyOverviewProps) {
  const location = [
    property.location?.address,
    property.location?.city,
    property.location?.state,
    property.location?.country,
  ]
    .filter(Boolean)
    .join(", ");
  return (
    <header className={styles.overview}>
      <div>
        <div className={styles.badges}>
          <span>{propertyTypeLabels[property.propertyType] ?? "Property"}</span>
          {property.isParkingIncluded && <span>Parking included</span>}
        </div>
        <h1>{property.name}</h1>
        <div className={styles.meta}>
          {location && <span>{location}</span>}
          {reviewSummary?.averageRating != null && (
            <>
              {location && <span aria-hidden>·</span>}
              <a href="#tenant-reviews">
                <span aria-hidden>★</span>{" "}
                {reviewSummary.averageRating.toFixed(1)}{" "}
                <span className={styles.reviewCount}>
                  ({reviewSummary.totalCount}{" "}
                  {reviewSummary.totalCount === 1 ? "review" : "reviews"})
                </span>
              </a>
            </>
          )}
        </div>
      </div>
      <div className={styles.headerPrice}>
        <strong>{rentFormat.format(rent)}</strong>
        <span>/mo</span>
      </div>
    </header>
  );
}
