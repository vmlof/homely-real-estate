"use client";

import AlertCard from "./components/alert-card";
import AlertEditor from "./components/alert-editor";
import { createAlertAction } from "./actions";
import type { AlertCriteria } from "./alert-preferences";
import { Bell } from "lucide-react";
import { toast } from "sonner";
import { SessionUser } from "@/lib/navigation";
import type { SavedAlert } from "./server/queries";

const PANEL =
  "bg-card border-border shadow-(--dashboard-shadow) min-w-0 rounded-2xl border p-5 sm:p-6";

interface PropertyAlertsProps {
  tenant: Pick<SessionUser, "id" | "email">;
  alerts: SavedAlert[] | null;
}

function EmptyAlertsState() {
  return (
    <div className={`${PANEL} grid justify-items-start gap-3`}>
      <span className="bg-accent text-accent-foreground grid size-10 place-items-center rounded-full">
        <Bell className="size-5" aria-hidden="true" />
      </span>
      <div>
        <h3 className="font-semibold">No saved alerts yet</h3>
        <p className="text-muted-foreground mt-1 text-sm">
          Create an alert to save your search criteria.
        </p>
      </div>
    </div>
  );
}

export default function PropertyAlerts({
  tenant,
  alerts,
}: PropertyAlertsProps) {
  const activeCount = alerts?.filter((alert) => alert.isActive).length ?? 0;

  async function createAlert(criteria: AlertCriteria) {
    const result = await createAlertAction(criteria, tenant.id);
    if (!result.ok) {
      toast.error(result.error);
      return false;
    }
    toast.success("Alert created.");
    return true;
  }

  return (
    <div className="mx-auto max-w-5xl">
      <header className="border-border flex flex-wrap items-end justify-between gap-3 border-b pb-6">
        <div>
          <h1 className="text-3xl font-bold tracking-tight">Property Alerts</h1>
          <p className="text-muted-foreground mt-2 max-w-xl text-sm">
            Save searches for the homes you want to find.
          </p>
        </div>

        {alerts !== null && (
          <p className="text-muted-foreground text-sm" aria-live="polite">
            <strong className="text-foreground">{activeCount}</strong>{" "}
            {activeCount === 1 ? "active alert" : "active alerts"}
          </p>
        )}
      </header>

      <p className="text-muted-foreground mt-4 text-sm">
        Matching listings are sent to your account email.
      </p>

      <div className="mt-6 grid items-start gap-6 xl:grid-cols-[minmax(0,1fr)_340px]">
        <section
          aria-labelledby="saved-alerts-heading"
          className="grid min-w-0 gap-4"
        >
          <h2
            id="saved-alerts-heading"
            className="text-muted-foreground text-xs font-semibold tracking-wider uppercase"
          >
            Saved alerts
          </h2>

          {alerts === null && (
            <p role="alert" className="text-muted-foreground py-4 text-sm">
              Unable to load your alerts.
            </p>
          )}

          {alerts?.length === 0 && <EmptyAlertsState />}

          {alerts && alerts.length > 0 && (
            <ul className="grid gap-4">
              {alerts.map((alert) => (
                <li key={alert.id}>
                  <AlertCard alert={alert} tenantId={tenant.id} />
                </li>
              ))}
            </ul>
          )}
        </section>

        <aside
          className={`${PANEL} scroll-mt-24 outline-none xl:sticky xl:top-24`}
          aria-labelledby="alert-editor-title"
        >
          <AlertEditor email={tenant.email} onSave={createAlert} />
        </aside>
      </div>
    </div>
  );
}
