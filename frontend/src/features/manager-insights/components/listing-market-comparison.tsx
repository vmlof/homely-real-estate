import type { ListingHealthItem } from "../types";

const positioningLabels = {
  AboveMarket: "Above market",
  Competitive: "Competitive",
  BelowMarket: "Below market",
  NoMarketData: "No market data",
} satisfies Record<ListingHealthItem["pricePositioning"], string>;

const rent = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
});
const difference = new Intl.NumberFormat("en-US", {
  style: "percent",
  maximumFractionDigits: 1,
  signDisplay: "exceptZero",
});

interface ListingMarketComparisonProps {
  listing: Pick<
    ListingHealthItem,
    | "propertyId"
    | "pricePerMonth"
    | "pricePositioning"
    | "priceDifferencePercentage"
    | "marketAverageRent"
  >;
}

export default function ListingMarketComparison({
  listing,
}: ListingMarketComparisonProps) {
  const {
    propertyId,
    pricePerMonth,
    pricePositioning,
    priceDifferencePercentage,
    marketAverageRent,
  } = listing;

  return (
    <section
      className="border-border border-t pt-4"
      aria-labelledby={`listing-pricing-${propertyId}`}
    >
      <div className="mb-3 flex flex-wrap items-baseline justify-between gap-2">
        <h3
          id={`listing-pricing-${propertyId}`}
          className="text-sm font-semibold"
        >
          Rent vs. market
        </h3>
        <p
          className={`text-xs font-semibold ${pricePositioning === "AboveMarket" ? "text-destructive" : "text-primary"}`}
        >
          {positioningLabels[pricePositioning]}
          {priceDifferencePercentage !== null &&
            ` · ${difference.format(priceDifferencePercentage / 100)}`}
        </p>
      </div>
      <dl className="bg-muted grid grid-cols-2 gap-3 rounded-sm p-3 text-sm tabular-nums">
        <div>
          <dt className="text-muted-foreground text-xs">
            Current monthly rent
          </dt>
          <dd className="mt-1 font-semibold">{rent.format(pricePerMonth)}</dd>
        </div>
        <div>
          <dt className="text-muted-foreground text-xs">Market average</dt>
          <dd className="mt-1 font-semibold">
            {marketAverageRent === null ? "—" : rent.format(marketAverageRent)}
          </dd>
        </div>
      </dl>
    </section>
  );
}
