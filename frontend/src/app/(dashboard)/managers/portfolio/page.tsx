import Header from "@/components/Header";
import PortfolioOverviewView from "@/features/manager-insights/components/portfolio-overview-view";
import { getPortfolioOverview } from "@/features/manager-insights/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { requireUser } from "@/lib/session";

export default async function PortfolioPage() {
  const user = await requireUser(Role.Manager);
  const initialData = await getPortfolioOverview().catch(() => undefined);

  return (
    <section>
      <Header
        title="Portfolio Overview"
        subtitle="Track occupancy, rental income, and upcoming lease expirations."
      />
      <PortfolioOverviewView user={user} initialData={initialData} />
    </section>
  );
}
