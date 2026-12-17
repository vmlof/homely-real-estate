import styles from "@/app/(dashboard)/managers/manager.module.css";
import type { TenantApplication } from "../schema";

const dateFormat = new Intl.DateTimeFormat("en-US", {
  dateStyle: "medium",
  timeZone: "UTC",
});

export default function ApplicationStatusDetails({
  application,
}: {
  application: Pick<
    TenantApplication,
    | "status"
    | "applicationDate"
    | "lease"
    | "approvedAt"
    | "preferredMoveInDate"
  >;
}) {
  const { status, applicationDate, lease, approvedAt, preferredMoveInDate } =
    application;
  const dates = [{ label: "Submitted", date: applicationDate }];
  if (preferredMoveInDate) {
    dates.push({ label: "Preferred move-in", date: preferredMoveInDate });
  }
  if (approvedAt) {
    dates.push({ label: "Approved", date: approvedAt });
  }
  if (lease) {
    dates.push(
      { label: "Lease begins", date: lease.startDate },
      { label: "Lease ends", date: lease.endDate },
    );
  }
  return (
    <dl className={styles.applicationTimeline}>
      <div className={styles.applicationDetail}>
        <dt>Application status</dt>
        <dd>
          <span className={styles.status} data-status={status}>
            {status}
          </span>
        </dd>
      </div>
      {dates.map(({ label, date }) => (
        <div className={styles.applicationDetail} key={label}>
          <dt>{label}</dt>
          <dd>
            <time dateTime={date}>{dateFormat.format(new Date(date))}</time>
          </dd>
        </div>
      ))}
    </dl>
  );
}
