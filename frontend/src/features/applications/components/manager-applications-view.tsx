"use client";

import { useQuery } from "@tanstack/react-query";
import { CircleCheck, Clock3, FileText } from "lucide-react";
import DashboardStats from "@/components/DashboardStats";
import { Button } from "@/components/ui/button";
import { useSession } from "@/features/auth/queries";
import { Role, type SessionUser } from "@/lib/auth/auth-types";
import { isApiError } from "@/lib/http/api-error";
import { managerApplicationsOptions } from "../queries";
import ManagerApplicationList from "./manager-application-list";

export default function ManagerApplicationsView() {
  const session = useSession();
  const user = session.data?.user;

  if (session.isPending) return <p role="status">Checking your session…</p>;
  if (session.isError || user?.role !== Role.Manager) {
    return (
      <p role="alert">
        A valid manager session is required to view applications.
      </p>
    );
  }

  return <ManagerApplications key={user.id} user={user} />;
}

function ManagerApplications({ user }: { user: SessionUser }) {
  const { data, error, isPending, isFetching, refetch } = useQuery(
    managerApplicationsOptions(user),
  );

  if (isPending) return <p role="status">Loading applications…</p>;
  if (isApiError(error) && (error.status === 401 || error.status === 403)) {
    return (
      <p role="alert">
        A valid manager session is required to view applications.
      </p>
    );
  }

  const counts = { All: data?.length ?? 0, Pending: 0, Approved: 0, Denied: 0 };
  for (const { status } of data ?? []) counts[status]++;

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
      {data && (
        <>
          <DashboardStats
            items={[
              {
                label: "Needs your review",
                value: counts.Pending,
                Icon: Clock3,
              },
              { label: "Approved", value: counts.Approved, Icon: CircleCheck },
              {
                label: "Total applications",
                value: counts.All,
                Icon: FileText,
              },
            ]}
          />
          <ManagerApplicationList
            applications={data}
            counts={counts}
            user={user}
          />
        </>
      )}
    </>
  );
}
