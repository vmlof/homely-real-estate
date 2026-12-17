import Link from "next/link";
import styles from "@/app/(dashboard)/managers/manager.module.css";
import type { SessionUser } from "@/lib/auth/auth-types";
import type { ListingHealthItem } from "../types";
import ListingHealthRecommendations from "./listing-health-recommendations";
import ListingHealthScore, { listingStatuses } from "./listing-health-score";
import ListingMarketComparison from "./listing-market-comparison";
import ListingRentForm from "./listing-rent-form";

interface ListingHealthCardProps {
  listing: ListingHealthItem;
  user: SessionUser;
}

export default function ListingHealthCard({
  listing,
  user,
}: ListingHealthCardProps) {
  const {
    propertyId,
    propertyName,
    score,
    status,
    city,
    beds,
    recommendations,
  } = listing;
  const health = listingStatuses[status];

  return (
    <article
      className={styles.panel}
      aria-labelledby={`listing-title-${propertyId}`}
    >
      <header className={`${styles.panelHeader} flex-wrap`}>
        <div className="min-w-0">
          <h2
            id={`listing-title-${propertyId}`}
            className={`${styles.sectionTitle} wrap-break-word`}
          >
            <Link
              href={`/managers/properties/${propertyId}`}
              className="hover:underline"
            >
              {propertyName}
            </Link>
          </h2>
          <p className="text-muted-foreground mt-1 text-xs">
            {city} · {beds} {beds === 1 ? "bedroom" : "bedrooms"}
          </p>
        </div>
        <span
          className={`rounded-sm px-2.5 py-1 text-xs font-semibold ${health.badge}`}
        >
          {health.label}
        </span>
      </header>

      <div className="grid gap-5 p-4 sm:p-5">
        <ListingHealthScore
          propertyId={propertyId}
          score={score}
          status={status}
        />
        <ListingMarketComparison listing={listing} />
        <ListingHealthRecommendations
          propertyId={propertyId}
          recommendations={recommendations}
        />
        <ListingRentForm listing={listing} user={user} />
      </div>
    </article>
  );
}
