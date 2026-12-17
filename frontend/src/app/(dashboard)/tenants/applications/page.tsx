import { dehydrate, HydrationBoundary } from "@tanstack/react-query";
import Header from "@/components/Header";
import TenantApplicationsView from "@/features/applications/components/tenant-applications-view";
import { tenantApplicationsKey } from "@/features/applications/keys";
import { getTenantApplications } from "@/features/applications/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { getQueryClient } from "@/lib/query/query-client";
import { requireUser } from "@/lib/session";

export default async function Applications() {
  const user = await requireUser(Role.Tenant);
  const queryClient = getQueryClient();
  await queryClient.prefetchQuery({
    queryKey: tenantApplicationsKey(user),
    queryFn: getTenantApplications,
  });

  return (
    <div className="dashboard-container">
      <Header
        title="Applications"
        subtitle="Track and manage your property rental applications"
      />

      <HydrationBoundary state={dehydrate(queryClient)}>
        <TenantApplicationsView />
      </HydrationBoundary>
    </div>
  );
}
