"use client";

import { useQuery } from "@tanstack/react-query";
import { useState } from "react";
import dashboard from "@/app/(dashboard)/dashboard.module.css";
import styles from "@/app/(dashboard)/managers/manager.module.css";
import type { SessionUser } from "@/lib/auth/auth-types";
import { listingHealthOptions } from "../queries";
import type { ListingHealthItem } from "../types";
import ListingHealthCard from "./listing-health-card";
import { listingStatuses } from "./listing-health-score";

interface ListingHealthViewProps {
  user: SessionUser;
  initialData?: ListingHealthItem[];
}

const statuses = [
  "Healthy",
  "NeedsAttention",
  "Critical",
] as const satisfies readonly ListingHealthItem["status"][];
const scoreFormat = new Intl.NumberFormat("en-US", {
  maximumFractionDigits: 1,
});

export default function ListingHealthView({
  user,
  initialData,
}: ListingHealthViewProps) {
  const [filter, setFilter] = useState<ListingHealthItem["status"] | "all">(
    "all",
  );
  const query = useQuery({
    ...listingHealthOptions(user),
    initialData,
    staleTime: 30_000,
  });

  if (query.isPending) {
    return (
      <p role="status" className="text-muted-foreground">
        Loading listing health…
      </p>
    );
  }

  if (!query.data) {
    return (
      <div className={`${styles.panel} grid justify-items-start gap-3 p-5`}>
        <p role="alert">Unable to load listing health.</p>
        <button
          type="button"
          className={styles.outlineAction}
          onClick={() => void query.refetch()}
        >
          Try again
        </button>
      </div>
    );
  }

  const listings = query.data;
  const average = listings.length
    ? listings.reduce((sum, listing) => sum + listing.score, 0) /
      listings.length
    : null;
  const counts = { Healthy: 0, NeedsAttention: 0, Critical: 0 };
  for (const listing of listings) counts[listing.status]++;
  const visible =
    filter === "all"
      ? listings
      : listings.filter((listing) => listing.status === filter);

  return (
    <div className="grid gap-5">
      {query.isError && (
        <p role="status" className="text-muted-foreground text-sm">
          Could not refresh. Showing the last available data.
        </p>
      )}
      <div
        className={`${styles.panel} grid items-center gap-4 p-4 lg:grid-cols-[auto_minmax(0,1fr)] lg:justify-items-start`}
      >
        <dl className="lg:border-border pr-5 lg:border-r">
          <dt className="text-muted-foreground text-sm">
            Average portfolio score
          </dt>
          <dd className={dashboard.statValue}>
            {average === null ? "—" : scoreFormat.format(average)}
            {average !== null && (
              <span className="text-muted-foreground text-sm font-normal">
                {" "}
                / 100
              </span>
            )}
          </dd>
        </dl>
        <div
          role="group"
          aria-label="Filter by listing health"
          className={styles.filters}
        >
          <button
            type="button"
            className={`${styles.filter} aria-pressed:bg-card cursor-pointer`}
            aria-pressed={filter === "all"}
            onClick={() => setFilter("all")}
          >
            All <span className={styles.filterCount}>{listings.length}</span>
          </button>
          {statuses.map((status) => (
            <button
              key={status}
              type="button"
              className={`${styles.filter} aria-pressed:bg-card cursor-pointer`}
              aria-pressed={filter === status}
              onClick={() => setFilter(status)}
            >
              {listingStatuses[status].label}{" "}
              <span className={styles.filterCount}>{counts[status]}</span>
            </button>
          ))}
        </div>
      </div>

      {visible.length === 0 ? (
        <p className={`${styles.panel} text-muted-foreground p-5 text-sm`}>
          {listings.length === 0
            ? "Add a property to see its listing health."
            : "No listings match this status."}
        </p>
      ) : (
        <ul className="grid items-start gap-4 xl:grid-cols-2">
          {visible.map((listing) => (
            <li key={listing.propertyId}>
              <ListingHealthCard listing={listing} user={user} />
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
