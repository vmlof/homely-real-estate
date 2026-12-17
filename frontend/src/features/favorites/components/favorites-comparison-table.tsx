import type { ReactNode } from "react";
import { expenseCurrency } from "@/features/expenses/expense-estimate";
import type { compareFavorites } from "../compare";
import ComparisonPropertyHeading from "./comparison-property-heading";
import styles from "./favorites-comparison.module.css";

type Comparison = ReturnType<typeof compareFavorites>;
type ComparedProperty = Comparison["items"][number];

interface ComparisonRow {
  label: string;
  value: (item: ComparedProperty) => ReactNode;
  detail?: (item: ComparedProperty) => string;
  winner?: number | null;
  badge?: string;
  featured?: boolean;
  estimated?: boolean;
}

const area = new Intl.NumberFormat("en-US");
const date = new Intl.DateTimeFormat("en-US", {
  dateStyle: "medium",
  timeZone: "UTC",
});
const money = (cents: number) => expenseCurrency.format(cents / 100);

interface FavoritesComparisonTableProps {
  comparison: Comparison;
  today: string;
  isRemoving: boolean;
  onRemove: (id: number) => void;
  onApply: (id: number) => void;
}

export default function FavoritesComparisonTable({
  comparison,
  today,
  isRemoving,
  onRemove,
  onApply,
}: FavoritesComparisonTableProps) {
  const groups: { label: string; rows: ComparisonRow[] }[] = [
    {
      label: "Pricing",
      rows: [
        {
          label: "Monthly rent",
          value: ({ monthlyRent }) => money(monthlyRent),
          winner: comparison.lowestRent,
          badge: "Lowest",
        },
        {
          label: "Initial move-in cost",
          value: ({ moveInCost }) => money(moveInCost),
          detail: ({ property }) =>
            `First month + ${expenseCurrency.format(property.securityDeposit)} deposit + ${expenseCurrency.format(property.applicationFee)} fee`,
          winner: comparison.lowestMoveInCost,
          badge: "Lowest",
          featured: true,
        },
        {
          label: "Estimated monthly cost",
          value: ({ monthlyCost }) =>
            monthlyCost === null ? "—" : money(monthlyCost),
          detail: ({ monthlyCost, monthlyRent }) => {
            if (monthlyCost === null) return "Check the estimates below";
            const expenses = monthlyCost - monthlyRent;
            return expenses
              ? `Includes ${money(expenses)} in monthly expenses`
              : "Rent only · add estimates below";
          },
          winner: comparison.lowestMonthlyCost,
          badge: "Lowest",
          estimated: true,
        },
      ],
    },
    {
      label: "Space & policies",
      rows: [
        {
          label: "Bedrooms · bathrooms",
          value: ({ property }) => `${property.beds} · ${property.baths}`,
        },
        {
          label: "Area",
          value: ({ property }) => `${area.format(property.squareFeet)} sq ft`,
          winner: comparison.largestArea,
          badge: "Largest",
        },
        {
          label: "Pets & parking",
          value: ({ property }) => (
            <span className={styles.policies}>
              <span data-included={property.isPetsAllowed}>
                {property.isPetsAllowed ? "Pets allowed" : "Pets not allowed"}
              </span>
              <span data-included={property.isParkingIncluded}>
                {property.isParkingIncluded
                  ? "Parking included"
                  : "Parking not included"}
              </span>
            </span>
          ),
        },
      ],
    },
    {
      label: "Reviews & availability",
      rows: [
        {
          label: "Average rating",
          value: ({ property, reviewCount }) =>
            reviewCount > 0 && property.averageRating !== null ? (
              <strong>{property.averageRating.toFixed(1)} / 5</strong>
            ) : null,
          detail: ({ reviewCaption }) => reviewCaption,
        },
        {
          label: "Available from",
          value: ({ property }) =>
            !property.availableFrom ? (
              "Check with the manager"
            ) : property.availableFrom <= today ? (
              <span className={styles.available}>Available now</span>
            ) : (
              <time dateTime={property.availableFrom}>
                {date.format(new Date(property.availableFrom))}
              </time>
            ),
        },
      ],
    },
  ];

  return (
    <div
      className={styles.tableWrap}
      role="region"
      aria-label="Side-by-side favorites comparison"
      tabIndex={0}
    >
      <table className={styles.table} data-columns={comparison.items.length}>
        <caption className="sr-only">
          Saved properties compared side by side
        </caption>
        <colgroup>
          <col className={styles.labelColumn} />
          {comparison.items.map(({ property }) => (
            <col key={property.id} />
          ))}
        </colgroup>
        <thead>
          <tr>
            <th scope="col" className={styles.corner}>
              Highlights mark the single best value in each row.
            </th>
            {comparison.items.map(({ property }) => (
              <ComparisonPropertyHeading
                key={property.id}
                property={property}
                today={today}
                isRemoving={isRemoving}
                onRemove={onRemove}
                onApply={onApply}
              />
            ))}
          </tr>
        </thead>
        {groups.map(({ label, rows }) => (
          <tbody key={label}>
            <tr className={styles.sectionRow}>
              <th colSpan={comparison.items.length + 1} scope="rowgroup">
                {label}
              </th>
            </tr>
            {rows.map(
              ({
                label: rowLabel,
                value,
                detail,
                winner,
                badge,
                featured,
                estimated,
              }) => (
                <tr
                  key={rowLabel}
                  className={
                    featured
                      ? styles.moveInRow
                      : estimated
                        ? styles.costRow
                        : undefined
                  }
                >
                  <th scope="row">{rowLabel}</th>
                  {comparison.items.map((item) => (
                    <td key={item.property.id}>
                      <span className={styles.cellValue}>
                        <span
                          className={featured ? styles.moveInFigure : undefined}
                        >
                          {value(item)}
                        </span>
                        {winner === item.property.id && badge && (
                          <span className={styles.badge}>{badge}</span>
                        )}
                      </span>
                      {detail && <small>{detail(item)}</small>}
                    </td>
                  ))}
                </tr>
              ),
            )}
          </tbody>
        ))}
      </table>
    </div>
  );
}
