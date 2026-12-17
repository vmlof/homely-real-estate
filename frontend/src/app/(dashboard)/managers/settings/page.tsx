import { dehydrate, HydrationBoundary, noop } from "@tanstack/react-query";
import SettingsView from "@/features/profile/components/settings-view";
import { settingsKey } from "@/features/profile/keys";
import { getUserSettings } from "@/features/profile/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { getQueryClient } from "@/lib/query/query-client";
import { requireUser } from "@/lib/session";

export default async function ManagerSettings() {
  const user = await requireUser(Role.Manager);
  const queryClient = getQueryClient();
  await queryClient
    .query({
      queryKey: settingsKey(user),
      queryFn: getUserSettings,
    })
    .catch(noop);

  return (
    <HydrationBoundary state={dehydrate(queryClient)}>
      <SettingsView
        managerLayout
        title="Manager settings"
        accountType="Property manager"
        user={user}
      />
    </HydrationBoundary>
  );
}
