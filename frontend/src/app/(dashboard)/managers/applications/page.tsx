import { dehydrate, HydrationBoundary } from "@tanstack/react-query";
import Header from "@/components/Header";
import ManagerApplicationsView from "@/features/applications/components/manager-applications-view";
import { managerApplicationsKey } from "@/features/applications/keys";
import { getManagerApplications } from "@/features/applications/server/queries";
import ManagerTerminationRequests from "@/features/lease-termination/components/manager-termination-requests";
import { getManagerTerminationRequests } from "@/features/lease-termination/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { getQueryClient } from "@/lib/query/query-client";
import { requireUser } from "@/lib/session";

export default async function Applications() {
  const user = await requireUser(Role.Manager);
  const queryClient = getQueryClient();
  const [terminationRequests] = await Promise.all([
    getManagerTerminationRequests().catch(() => null),
    queryClient
      .query({
        queryKey: managerApplicationsKey(user),
        queryFn: getManagerApplications,
      })
      .catch(() => {}),
  ]);

  return (
    <div>
      <Header
        title="Applications"
        subtitle="Review applications for your property listings."
      />
      <HydrationBoundary state={dehydrate(queryClient)}>
        <ManagerApplicationsView />
      </HydrationBoundary>
      <ManagerTerminationRequests
        key={user.id}
        requests={terminationRequests}
        user={user}
      />
    </div>
  );
}
