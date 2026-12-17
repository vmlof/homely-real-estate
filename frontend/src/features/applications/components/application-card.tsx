import { MapPin } from "lucide-react";
import { useId, type ReactNode } from "react";
import styles from "@/app/(dashboard)/managers/manager.module.css";
import PropertyThumbnail from "@/features/manager/components/property-thumbnail";
import { managerRent } from "@/features/manager/presentation";
import type { TenantApplication } from "../schema";
import ApplicationContact from "./application-contact";
import ApplicationMessage from "./application-message";
import ApplicationStatusDetails from "./application-status-details";

interface ApplicationCardProps {
  application: Pick<
    TenantApplication,
    | "property"
    | "status"
    | "applicationDate"
    | "lease"
    | "approvedAt"
    | "preferredMoveInDate"
    | "requestedLeaseMonths"
    | "offeredSecurityDeposit"
    | "offeredApplicationFee"
  >;
  contact: TenantApplication["manager"];
  contactLabel: string;
  applicantMessage?: string | null;
  heading: "h2" | "h3";
  eagerPhoto: boolean;
  photoFallback?: string;
  statusMessage: string;
  children: ReactNode;
}

export default function ApplicationCard({
  application,
  contact,
  contactLabel,
  applicantMessage = null,
  heading: Heading,
  eagerPhoto,
  photoFallback,
  statusMessage,
  children,
}: ApplicationCardProps) {
  const { property } = application;
  const headingId = useId();

  return (
    <article className={styles.panel} aria-labelledby={headingId}>
      <div className={styles.applicationMain}>
        <div className={styles.applicationColumns}>
          <div className={styles.applicationProperty}>
            <span className={styles.applicationPhoto}>
              <PropertyThumbnail
                src={property.photoUrls[0]}
                fallback={photoFallback}
                eager={eagerPhoto}
                sizes="(max-width: 640px) 110px, 180px"
              />
            </span>
            <div>
              <Heading id={headingId}>{property.name}</Heading>
              <p className={styles.applicationLocation}>
                <MapPin size={14} aria-hidden="true" />
                {[property.city, property.country].filter(Boolean).join(", ")}
              </p>
              <strong className={styles.applicationRent}>
                {managerRent.format(property.pricePerMonth)}{" "}
                <small>/ month</small>
              </strong>
              {application.requestedLeaseMonths && (
                <p>{application.requestedLeaseMonths}-month lease requested</p>
              )}
              {application.offeredSecurityDeposit != null && (
                <p>Security deposit {managerRent.format(application.offeredSecurityDeposit)}</p>
              )}
              {application.offeredApplicationFee != null && (
                <p>Application fee {managerRent.format(application.offeredApplicationFee)}</p>
              )}
            </div>
          </div>

          <ApplicationStatusDetails application={application} />
          <ApplicationContact contact={contact} label={contactLabel} />
        </div>
        <ApplicationMessage
          message={applicantMessage}
          className={styles.applicationMessage}
        />
      </div>

      <footer className={styles.applicationFooter}>
        <p className="text-muted-foreground">{statusMessage}</p>
        <div className={styles.applicationActions}>{children}</div>
      </footer>
    </article>
  );
}
