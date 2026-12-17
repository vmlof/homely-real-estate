"use client";

import { useQuery } from "@tanstack/react-query";
import styles from "@/app/(dashboard)/managers/manager.module.css";
import { Button } from "@/components/ui/button";
import { useSession } from "@/features/auth/queries";
import { Role, type SessionUser } from "@/lib/auth/auth-types";
import { isApiError } from "@/lib/http/api-error";
import { tenantApplicationsOptions } from "../queries";
import ApplicationCard from "./application-card";
import DownloadAgreementButton from "./download-agreement-button";

const sessionError = "A valid tenant session is required to view applications.";
const statusMessage = {
  Pending: "Your application is pending approval.",
  Denied: "Your application has been denied.",
  Approved: "Your application has been approved.",
};

export default function TenantApplicationsView() {
  const session = useSession();
  const user = session.data?.user;

  if (session.isPending) return <p role="status">Checking your session…</p>;
  if (session.isError || user?.role !== Role.Tenant) {
    return <p role="alert">{sessionError}</p>;
  }

  return <TenantApplications key={user.id} user={user} />;
}

function TenantApplications({ user }: { user: SessionUser }) {
  const { data, error, isPending, isFetching, refetch } = useQuery(
    tenantApplicationsOptions(user),
  );

  if (isPending) return <p role="status">Loading applications…</p>;
  if (isApiError(error) && (error.isUnauthorized || error.isForbidden)) {
    return <p role="alert">{sessionError}</p>;
  }

  return (
    <>
      {error && (
        <div className="mb-5 flex flex-wrap items-center gap-3">
          <p role="alert">Unable to load the latest applications.</p>
          <Button
            type="button"
            variant="outline"
            disabled={isFetching}
            onClick={() => void refetch()}
          >
            Try again
          </Button>
        </div>
      )}
      {!error && data?.length === 0 && <p>You have no applications yet.</p>}
      {data && data.length > 0 && (
        <ul className={styles.applicationList}>
          {data.map((application, index) => (
            <li key={application.id}>
              <ApplicationCard
                application={application}
                contact={application.manager}
                contactLabel="Manager"
                heading="h2"
                eagerPhoto={index === 0}
                statusMessage={statusMessage[application.status]}
              >
                <DownloadAgreementButton />
              </ApplicationCard>
            </li>
          ))}
        </ul>
      )}
    </>
  );
}
