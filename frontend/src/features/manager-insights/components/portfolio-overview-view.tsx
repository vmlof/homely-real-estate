"use client";

import { useQuery } from "@tanstack/react-query";
import Link from "next/link";
import dashboard from "@/app/(dashboard)/dashboard.module.css";
import styles from "@/app/(dashboard)/managers/manager.module.css";
import type { SessionUser } from "@/lib/auth/auth-types";
import { portfolioOverviewOptions } from "../queries";
import type { PortfolioOverviewResponse } from "../types";

const rent = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
});

const percentage = new Intl.NumberFormat("en-US", {
  style: "percent",
  maximumFractionDigits: 1,
});

const relativePercentage = new Intl.NumberFormat("en-US", {
  style: "percent",
  maximumFractionDigits: 1,
  signDisplay: "exceptZero",
});

const leaseDate = new Intl.DateTimeFormat("en-US", {
  dateStyle: "medium",
  timeZone: "UTC",
});

interface PortfolioOverviewViewProps {
  user: SessionUser;
  initialData?: PortfolioOverviewResponse;
}

export default function PortfolioOverviewView({
  user,
  initialData,
}: PortfolioOverviewViewProps) {
  const query = useQuery({
    ...portfolioOverviewOptions(user),
    initialData,
    staleTime: 30_000,
  });
  if (query.isPending)
    return (
      <p role="status" className="text-muted-foreground">
        Loading your portfolio…
      </p>
    );
  if (!query.data) {
    return (
      <div className={`${styles.panel} grid justify-items-start gap-3 p-5`}>
        <p role="alert">Unable to load your portfolio.</p>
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

  const { summary, applicationFunnel, expiringLeases, marketBenchmarks } =
    query.data;
  const stats = [
    {
      label: "Occupancy rate",
      value: percentage.format(summary.occupancyRatePercentage / 100),
      note: `${summary.occupiedProperties} occupied · ${summary.vacantProperties} vacant · ${summary.totalProperties} total`,
    },
    {
      label: "Monthly recurring revenue",
      value: rent.format(summary.monthlyRecurringRevenue),
      note: "From active leases",
    },
    {
      label: "Potential monthly revenue",
      value: rent.format(summary.potentialMonthlyRevenue),
      note: "At current asking rents",
    },
    {
      label: "Average property rating",
      value:
        summary.averagePortfolioRating === null
          ? "—"
          : `${summary.averagePortfolioRating} / 5`,
      note: `${summary.totalReviews} ${summary.totalReviews === 1 ? "review" : "reviews"}`,
    },
  ];
  const funnel = [
    {
      label: "Pending",
      count: applicationFunnel.pendingCount,
      color: "bg-muted-foreground",
    },
    {
      label: "Approved",
      count: applicationFunnel.approvedCount,
      color: "bg-primary",
    },
    {
      label: "Denied",
      count: applicationFunnel.deniedCount,
      color: "bg-destructive",
    },
  ];

  return (
    <div className="grid gap-5">
      {query.isError && (
        <p role="status" className="text-muted-foreground text-sm">
          Could not refresh. Showing the last available data.
        </p>
      )}
      <dl className="grid gap-3 min-[530px]:grid-cols-2 xl:grid-cols-4">
        {stats.map(({ label, value, note }) => (
          <div
            key={label}
            className={`${styles.panel} grid content-start gap-2 p-4`}
          >
            <dt className="text-muted-foreground text-sm">{label}</dt>
            <dd className={dashboard.statValue}>{value}</dd>
            <dd className="text-muted-foreground text-xs">{note}</dd>
          </div>
        ))}
      </dl>

      <div className="grid min-w-0 gap-5 min-[1150px]:grid-cols-[minmax(0,2fr)_minmax(0,3fr)]">
        <section aria-labelledby="portfolio-funnel" className={styles.panel}>
          <header className={`${styles.panelHeader} flex-wrap`}>
            <h2 id="portfolio-funnel" className={styles.sectionTitle}>
              Application funnel
            </h2>
            <Link
              href="/managers/applications"
              className={styles.outlineAction}
            >
              View applications
            </Link>
          </header>
          {applicationFunnel.totalCount === 0 ? (
            <p className="text-muted-foreground p-5 text-sm">
              No applications yet.
            </p>
          ) : (
            <div className="grid gap-4 p-5">
              <p className="text-muted-foreground flex justify-between gap-2 text-sm">
                <span>{applicationFunnel.totalCount} total</span>
                <span>
                  {percentage.format(
                    applicationFunnel.approvalRatePercentage / 100,
                  )}{" "}
                  approval rate
                </span>
              </p>
              <dl className="grid gap-3">
                {funnel.map(({ label, count, color }) => (
                  <div key={label}>
                    <div className="mb-1 flex justify-between gap-2 text-sm">
                      <dt>{label}</dt>
                      <dd className="tabular-nums">{count}</dd>
                    </div>
                    <div
                      aria-hidden="true"
                      className="bg-muted h-1.5 overflow-hidden rounded-sm"
                    >
                      <div
                        className={`h-full ${color}`}
                        style={{
                          width: percentage.format(
                            count / applicationFunnel.totalCount,
                          ),
                        }}
                      />
                    </div>
                  </div>
                ))}
              </dl>
            </div>
          )}
        </section>

        <section aria-labelledby="portfolio-leases" className={styles.panel}>
          <header className={`${styles.panelHeader} flex-wrap`}>
            <h2 id="portfolio-leases" className={styles.sectionTitle}>
              Lease expirations
            </h2>
            <span className="text-muted-foreground text-xs">
              Next 60 days &amp; past due
            </span>
          </header>
          {expiringLeases.length === 0 ? (
            <p className="text-muted-foreground p-5 text-sm">
              No upcoming or past-due lease expirations.
            </p>
          ) : (
            <ul className="divide-border divide-y px-5">
              {expiringLeases.map((lease) => (
                <li
                  key={lease.leaseId}
                  className="flex flex-wrap items-baseline justify-between gap-x-4 gap-y-1 py-3 text-sm"
                >
                  <div className="wrap-break-words min-w-0">
                    <Link
                      className="hover:underline"
                      href={`/managers/properties/${lease.propertyId}`}
                    >
                      {lease.propertyName}
                    </Link>
                    <p className="text-muted-foreground text-xs">
                      {lease.tenantName} · {rent.format(lease.monthlyRent)} / mo
                    </p>
                  </div>
                  <div className="text-right">
                    <time dateTime={lease.endDate}>
                      {leaseDate.format(new Date(lease.endDate))}
                    </time>
                    <p
                      className={`text-xs ${
                        lease.daysRemaining < 0
                          ? "text-destructive font-semibold"
                          : lease.daysRemaining <= 7
                            ? "text-primary font-semibold"
                            : "text-muted-foreground"
                      }`}
                    >
                      {lease.daysRemaining === 0
                        ? "Ends today"
                        : lease.daysRemaining < 0
                          ? `${Math.abs(lease.daysRemaining)} days past due`
                          : `${lease.daysRemaining} days left`}
                    </p>
                  </div>
                </li>
              ))}
            </ul>
          )}
        </section>
      </div>

      <section aria-labelledby="portfolio-market" className={styles.panel}>
        <header className={styles.panelHeader}>
          <h2 id="portfolio-market" className={styles.sectionTitle}>
            Market benchmarks
          </h2>
        </header>
        {marketBenchmarks.length === 0 ? (
          <p className="text-muted-foreground p-5 text-sm">
            Add a property to compare asking rents in its market.
          </p>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full min-w-xl text-left text-sm tabular-nums">
              <thead className="bg-muted text-muted-foreground">
                <tr>
                  {[
                    "City",
                    "Beds",
                    "Properties",
                    "Your average",
                    "Market average",
                    "Difference",
                  ].map((label) => (
                    <th
                      key={label}
                      scope="col"
                      className="px-4 py-3 font-medium"
                    >
                      {label}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody className="divide-border divide-y">
                {marketBenchmarks.map((benchmark) => (
                  <tr key={`${benchmark.city}:${benchmark.beds}`}>
                    <th scope="row" className="px-4 py-3 font-medium">
                      {benchmark.city}
                    </th>
                    <td className="px-4 py-3">{benchmark.beds}</td>
                    <td className="px-4 py-3">{benchmark.propertiesCount}</td>
                    <td className="px-4 py-3">
                      {rent.format(benchmark.managerAverageRent)}
                    </td>
                    <td className="px-4 py-3">
                      {benchmark.marketAverageRent === null
                        ? "—"
                        : rent.format(benchmark.marketAverageRent)}
                    </td>
                    <td className="px-4 py-3">
                      {benchmark.differencePercentage === null
                        ? "—"
                        : relativePercentage.format(
                            benchmark.differencePercentage / 100,
                          )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </div>
  );
}
