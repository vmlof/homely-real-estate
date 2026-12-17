import type { Metadata } from "next";
import PropertyAlerts from "@/features/alerts/property-alerts";
import { getTenantAlerts } from "@/features/alerts/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { requireUser } from "@/lib/session";

export const metadata: Metadata = { title: "Property Alerts" };

export default async function TenantAlertsPage() {
  const tenant = await requireUser(Role.Tenant);
  const alerts = await getTenantAlerts();
  return <PropertyAlerts key={tenant.id} tenant={tenant} alerts={alerts} />;
}
