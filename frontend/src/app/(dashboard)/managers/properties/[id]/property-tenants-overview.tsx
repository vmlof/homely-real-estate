import { ArrowDownToLine } from "lucide-react";
import type { Lease } from "@/types";
import manager from "../../manager.module.css";
import styles from "./property-tenants.module.css";

const rentFormat = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
});

const dateFormat = new Intl.DateTimeFormat("en-GB", { timeZone: "UTC" });

interface PropertyTenantsOverviewProps {
  leases: Lease[] | undefined;
  leasesError: boolean;
}

export default function PropertyTenantsOverview({
  leases,
  leasesError,
}: PropertyTenantsOverviewProps) {
  const leaseRecords = leases ?? [];
  const hasLeases = !leasesError && leases !== undefined;

  const tenantCount = new Set(leaseRecords.map(({ tenant }) => tenant.email))
    .size;
  const monthlyRent = leaseRecords.reduce(
    (total, lease) => total + lease.rent,
    0,
  );

  return (
    <>
      <dl
        className={`${manager.panel} ${styles.summary}`}
        aria-label="Rent summary"
      >
        <div>
          <dt>Tenants</dt>
          <dd>{hasLeases ? tenantCount : "Unavailable"}</dd>
        </div>
        <div>
          <dt>Monthly rent roll</dt>
          <dd>{hasLeases ? rentFormat.format(monthlyRent) : "Unavailable"}</dd>
        </div>
      </dl>

      <section className={manager.panel} aria-labelledby="tenants-title">
        <div className={`${manager.panelHeader} ${styles.panelHeader}`}>
          <div>
            <h2 id="tenants-title" className={manager.sectionTitle}>
              Tenants Overview
            </h2>
            <p className={styles.panelNote}>
              Agreement downloads are currently unavailable.
            </p>
          </div>
          <button className={manager.outlineAction} type="button" disabled>
            <ArrowDownToLine size={16} aria-hidden="true" />
            Download All
          </button>
        </div>

        {!hasLeases ? (
          <p className={styles.message} role="alert">
            Unable to load leases for this property.
          </p>
        ) : leaseRecords.length === 0 ? (
          <p className={styles.message}>This property has no leases.</p>
        ) : (
          <table
            className={styles.table}
            role="table"
            aria-labelledby="tenants-title"
          >
            <thead className={styles.tableHead} role="rowgroup">
              <tr role="row">
                <th role="columnheader" scope="col">
                  Tenant
                </th>
                <th role="columnheader" scope="col">
                  Lease period
                </th>
                <th role="columnheader" scope="col">
                  Monthly rent
                </th>
                <th role="columnheader" scope="col">
                  Contact
                </th>
                <th role="columnheader" scope="col">
                  <span className="sr-only">Agreement</span>
                </th>
              </tr>
            </thead>
            <tbody role="rowgroup">
              {leaseRecords.map(({ id, tenant, startDate, endDate, rent }) => {
                return (
                  <tr key={id} role="row">
                    <td className={styles.tenantCell} role="cell">
                      <div className={styles.tenant}>
                        <span className={styles.avatar} aria-hidden="true">
                          {Array.from(
                            tenant.name.trim(),
                          )[0]?.toLocaleUpperCase() || "?"}
                        </span>
                        <div>
                          <strong>{tenant.name}</strong>
                          <span>{tenant.email}</span>
                        </div>
                      </div>
                    </td>
                    <td role="cell">
                      <span className={styles.mobileLabel} aria-hidden="true">
                        Lease period
                      </span>
                      <span className={styles.leasePeriod}>
                        <time dateTime={startDate}>
                          {dateFormat.format(new Date(startDate))}
                        </time>
                        {" – "}
                        <time dateTime={endDate}>
                          {dateFormat.format(new Date(endDate))}
                        </time>
                      </span>
                    </td>
                    <td role="cell">
                      <span className={styles.mobileLabel} aria-hidden="true">
                        Monthly rent
                      </span>
                      <span className={styles.rent}>
                        {rentFormat.format(rent)}
                      </span>
                    </td>
                    <td role="cell">
                      <span className={styles.mobileLabel} aria-hidden="true">
                        Contact
                      </span>
                      <span>{tenant.phoneNumber || "—"}</span>
                    </td>
                    <td className={styles.actionCell} role="cell">
                      <button
                        className={manager.outlineAction}
                        type="button"
                        disabled
                      >
                        <ArrowDownToLine size={15} aria-hidden="true" />
                        Download Agreement
                      </button>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        )}
      </section>
    </>
  );
}
