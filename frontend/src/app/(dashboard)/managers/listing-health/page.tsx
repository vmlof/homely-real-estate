import Header from "@/components/Header";
import ListingHealthView from "@/features/manager-insights/components/listing-health-view";
import { getListingHealth } from "@/features/manager-insights/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { requireUser } from "@/lib/session";

export default async function ListingHealthPage() {
  const user = await requireUser(Role.Manager);
  const initialData = await getListingHealth().catch(() => undefined);

  return (
    <section>
      <Header
        title="Listing Health"
        subtitle="See which listings need attention and compare asking rents with the market."
      />
      <ListingHealthView user={user} initialData={initialData} />
    </section>
  );
}
