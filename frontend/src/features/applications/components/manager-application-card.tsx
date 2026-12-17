import Link from "next/link";
import styles from "@/app/(dashboard)/managers/manager.module.css";
import type { SessionUser } from "@/lib/auth/auth-types";
import type { ManagerApplication } from "../schema";
import ApplicationCard from "./application-card";
import ApplicationReviewButtons from "./application-review-buttons";
import DownloadAgreementButton from "./download-agreement-button";

const statusMessage = {
  Approved: "This application has been approved.",
  Denied: "This application has been denied.",
  Pending: "This application is pending review.",
};

interface ApplicationCardProps {
  application: ManagerApplication;
  eagerPhoto: boolean;
  user: SessionUser;
}

export default function ManagerApplicationCard({
  application,
  eagerPhoto,
  user,
}: ApplicationCardProps) {
  const { id, status, applicant, property, message } = application;

  return (
    <ApplicationCard
      application={application}
      contact={applicant}
      contactLabel="Applicant"
      applicantMessage={message}
      heading="h3"
      eagerPhoto={eagerPhoto}
      statusMessage={statusMessage[status]}
    >
      <Link
        href={`/managers/properties/${property.id}`}
        className={styles.propertyDetails}
      >
        Property details
      </Link>
      {status === "Pending" && (
        <ApplicationReviewButtons
          applicationId={id}
          preferredMoveInDate={application.preferredMoveInDate}
          requestedLeaseMonths={application.requestedLeaseMonths}
          applicantMessage={message}
          user={user}
        />
      )}
      {status === "Approved" && <DownloadAgreementButton />}
    </ApplicationCard>
  );
}
