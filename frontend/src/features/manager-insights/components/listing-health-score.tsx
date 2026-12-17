import dashboard from "@/app/(dashboard)/dashboard.module.css";
import type { ListingHealthItem } from "../types";

export const listingStatuses = {
  Healthy: {
    label: "Healthy",
    badge: "bg-accent text-primary",
    bar: "bg-primary",
  },
  NeedsAttention: {
    label: "Needs Attention",
    badge: "bg-amber-100 text-amber-900",
    bar: "bg-amber-600",
  },
  Critical: {
    label: "Critical",
    badge: "bg-destructive/10 text-destructive",
    bar: "bg-destructive",
  },
} satisfies Record<
  ListingHealthItem["status"],
  { label: string; badge: string; bar: string }
>;

interface ListingHealthScoreProps {
  propertyId: number;
  score: number;
  status: ListingHealthItem["status"];
}

export default function ListingHealthScore({
  propertyId,
  score,
  status,
}: ListingHealthScoreProps) {
  const health = listingStatuses[status];

  return (
    <div>
      <div className="mb-2 flex items-baseline justify-between gap-3">
        <span
          id={`listing-score-${propertyId}`}
          className="text-muted-foreground text-sm"
        >
          Health score
        </span>
        <span className={dashboard.statValue}>
          {score}
          <span className="text-muted-foreground text-sm font-normal">
            {" "}
            / 100
          </span>
        </span>
      </div>
      <div
        role="meter"
        aria-labelledby={`listing-score-${propertyId}`}
        aria-valuemin={0}
        aria-valuemax={100}
        aria-valuenow={score}
        className="bg-muted h-1.5 overflow-hidden rounded-full"
      >
        <div
          className={`h-full ${health.bar}`}
          style={{ width: `${score}%` }}
        />
      </div>
    </div>
  );
}
