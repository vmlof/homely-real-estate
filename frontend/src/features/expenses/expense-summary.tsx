import { ArrowRight, CircleCheck, Info, TriangleAlert } from "lucide-react";
import Link from "next/link";
import {
  expenseCurrency,
  housingBenchmark,
  type ExpenseEstimate,
} from "./expense-estimate";

const percentage = new Intl.NumberFormat("en-US", {
  style: "percent",
  maximumFractionDigits: 1,
});

function formatShare(amount: number, income: number) {
  return income > 0 ? percentage.format(amount / income) : "—";
}

function BudgetBreakdown({ estimate }: { estimate: ExpenseEstimate }) {
  const { rent, bills, income, remaining } = estimate;
  const rentWidth = income ? Math.min(rent / income, 1) : 0;
  const billsWidth = income ? Math.min(bills / income, 1 - rentWidth) : 0;
  const shortfall = income > 0 && remaining < 0;
  const rows = [
    { label: "Rent", color: "bg-foreground", cents: rent },
    { label: "Bills and fees", color: "bg-ring", cents: bills },
    {
      label: shortfall ? "Monthly shortfall" : "Income remaining",
      color: shortfall ? "bg-amber-700" : "bg-accent border border-border",
      cents: income ? Math.abs(remaining) : null,
    },
  ];

  return (
    <>
      {income > 0 && (
        <div className="relative mb-5 pt-6" aria-hidden="true">
          <div className="bg-accent border-border flex h-3.5 overflow-hidden rounded-full border">
            <span
              className="bg-foreground transition-[width] duration-300 motion-reduce:transition-none"
              style={{ width: `${rentWidth * 100}%` }}
            />
            <span
              className="bg-ring transition-[width] duration-300 motion-reduce:transition-none"
              style={{ width: `${billsWidth * 100}%` }}
            />
          </div>
          <div
            className="pointer-events-none absolute inset-y-0 flex -translate-x-1/2 flex-col items-center gap-0.5"
            style={{ left: `${housingBenchmark}%` }}
          >
            <span className="bg-background border-border rounded border px-1.5 py-0.5 text-[10px] leading-none font-semibold whitespace-nowrap">
              {housingBenchmark}% benchmark
            </span>
            <span className="border-foreground/70 h-full border-l border-dashed" />
          </div>
        </div>
      )}

      <dl className="border-border divide-border divide-y border-y text-sm tabular-nums">
        {rows.map(({ label, color, cents }) => (
          <div
            key={label}
            className="grid grid-cols-[minmax(0,1fr)_auto_auto] items-center gap-2 py-3"
          >
            <dt className="text-muted-foreground flex min-w-0 items-center gap-2">
              <span
                className={`size-2.5 shrink-0 rounded-xs ${color}`}
                aria-hidden="true"
              />
              {label}
            </dt>
            <dd className="text-right font-semibold">
              {cents === null ? "—" : expenseCurrency.format(cents / 100)}
            </dd>
            <dd className="text-muted-foreground min-w-10 text-right text-xs">
              {cents === null ? "—" : formatShare(cents, income)}
            </dd>
          </div>
        ))}
      </dl>
    </>
  );
}

interface ExpenseSumarryProps {
  estimate: ExpenseEstimate | null;
}

export default function ExpenseSummary({ estimate }: ExpenseSumarryProps) {
  const income = estimate?.income ?? 0;
  const needsAttention = !estimate || estimate.overBenchmark;
  const tone = needsAttention
    ? "border-[#e8cdbc] bg-[#f5e7df] text-[#783c26]"
    : "bg-accent border-border text-accent-foreground";
  const Icon = needsAttention ? TriangleAlert : income ? CircleCheck : Info;

  return (
    <>
      <h2
        id="expense-summary-title"
        className="font-(family-name:--dashboard-serif) text-[25px] leading-tight"
      >
        Monthly summary
      </h2>
      <p className="text-muted-foreground mt-4 text-xs font-semibold tracking-wider uppercase">
        Total monthly cost
      </p>
      <div className="mt-1 mb-5 flex flex-wrap items-baseline gap-x-3 gap-y-2">
        <output
          className="font-(family-name:--dashboard-serif) text-[clamp(2rem,4vw,3.25rem)] leading-none wrap-anywhere tabular-nums"
          aria-label="Total monthly cost"
        >
          {estimate ? expenseCurrency.format(estimate.total / 100) : "—"}
        </output>
        {estimate && income > 0 && (
          <span
            className={`rounded-full border px-2.5 py-1 text-xs font-semibold ${tone}`}
          >
            {formatShare(estimate.total, income)} of income
          </span>
        )}
      </div>

      {estimate && <BudgetBreakdown estimate={estimate} />}

      <div
        role="status"
        className={`mt-5 flex items-start gap-2.5 rounded-xl border p-3.5 text-sm ${tone}`}
      >
        <Icon className="mt-0.5 size-4 shrink-0" aria-hidden="true" />
        <div>
          {!estimate ? (
            <p>Correct the highlighted amounts to update your estimate.</p>
          ) : income === 0 ? (
            <p>Enter your monthly income to compare it with your costs.</p>
          ) : estimate.overBenchmark ? (
            <>
              <p className="font-semibold">
                Above the {housingBenchmark}% benchmark
              </p>
              <p className="mt-0.5">
                These costs would be {housingBenchmark}% of a monthly income of
                about {expenseCurrency.format(estimate.incomeAtBenchmark)}.
              </p>
            </>
          ) : (
            <>
              <p className="font-semibold">
                Within the {housingBenchmark}% benchmark
              </p>
              <p className="mt-0.5">
                Your estimated costs are at or below {housingBenchmark}% of
                gross monthly income.
              </p>
            </>
          )}
        </div>
      </div>

      <Link
        href="/tenants/residences"
        className="border-border bg-background hover:bg-muted focus-visible:ring-ring mt-5 flex min-h-10 items-center justify-between gap-3 rounded-lg border px-3 text-sm font-semibold focus-visible:ring-2"
      >
        View residences
        <ArrowRight className="size-4 shrink-0" aria-hidden="true" />
      </Link>
    </>
  );
}
