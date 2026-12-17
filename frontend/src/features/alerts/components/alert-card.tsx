import type { SavedAlert } from "../server/queries";
import { cn } from "cn";
import { useRef, useState, useTransition } from "react";
import { Trash2Icon } from "lucide-react";
import { toast } from "sonner";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogMedia,
  AlertDialogTitle,
  AlertDialogTrigger,
} from "@/components/ui/alert-dialog";
import { Button } from "@/components/ui/button";
import { deleteAlertAction, updateAlertPreferencesAction } from "../actions";
import AlertFrequency from "./alert-frequency";

interface AlertCardProps {
  alert: SavedAlert;
  tenantId: string;
}

const currencyFormatter = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
});

function buildAlertCriteriaLabels(alert: SavedAlert): string[] {
  const labels: string[] = [];

  if (alert.minimumBedRooms > 0) {
    const unit = alert.minimumBedRooms === 1 ? "bedroom" : "bedrooms";
    labels.push(`${alert.minimumBedRooms}+ ${unit}`);
  }

  if (alert.isPetAllowed) labels.push("Pets allowed");
  if (alert.isParkingIncluded) labels.push("Parking included");

  return labels;
}

interface AlertStatusBadgeProps {
  active: boolean;
}

function AlertStatusBadge({ active }: AlertStatusBadgeProps) {
  return (
    <span
      className={cn(
        "rounded-full px-3 py-1 text-xs font-semibold transition-colors",
        active
          ? "bg-accent text-accent-foreground"
          : "bg-muted text-muted-foreground",
      )}
    >
      {active ? "Active" : "Paused"}
    </span>
  );
}

export default function AlertCard({ alert, tenantId }: AlertCardProps) {
  const [pending, startTransition] = useTransition();
  const [deleteOpen, setDeleteOpen] = useState(false);
  const mutating = useRef(false);
  const formattedBudget = currencyFormatter.format(alert.maxMonthlyRent);
  const criteriaLabels = buildAlertCriteriaLabels(alert);
  const headingId = `alert-title-${alert.id}`;

  function save(
    action: () => Promise<{ ok: true } | { ok: false; error: string }>,
    message: string,
    onSuccess?: () => void,
  ) {
    if (mutating.current) return;
    mutating.current = true;
    startTransition(async () => {
      try {
        const result = await action();
        if (result.ok) {
          onSuccess?.();
          toast.success(message);
        } else {
          toast.error(result.error);
        }
      } catch {
        toast.error("Unable to update the alert. Please try again.");
      } finally {
        mutating.current = false;
      }
    });
  }

  return (
    <article
      aria-labelledby={headingId}
      className="bg-card border-border min-w-0 rounded-2xl border p-5 shadow-(--dashboard-shadow) transition-all sm:p-6"
    >
      <header className="flex flex-wrap items-start justify-between gap-3">
        <div>
          <h3
            id={headingId}
            className="font-(family-name:--dashboard-serif) text-2xl leading-tight wrap-break-word"
          >
            {alert.city}
          </h3>
          <p className="text-muted-foreground mt-1 text-sm">
            Up to {formattedBudget} / month
          </p>
        </div>

        <AlertStatusBadge active={alert.isActive} />
      </header>

      {criteriaLabels.length > 0 && (
        <ul className="mt-4 flex flex-wrap gap-2" aria-label="Alert criteria">
          {criteriaLabels.map((label) => (
            <li
              key={label}
              className="bg-background border-border rounded-full border px-3 py-1 text-xs"
            >
              {label}
            </li>
          ))}
        </ul>
      )}
      <footer className="border-border mt-4 flex flex-wrap items-end justify-between gap-4 border-t pt-4">
        <AlertFrequency
          name={`frequency-${alert.id}`}
          value={alert.frequency}
          disabled={pending}
          onChange={(frequency) =>
            save(
              () =>
                updateAlertPreferencesAction(alert.id, { frequency }, tenantId),
              "Alert frequency updated.",
            )
          }
        />
        <div
          className="flex flex-wrap gap-2"
          role="group"
          aria-label="Alert actions"
        >
          <AlertDialog
            open={deleteOpen}
            onOpenChange={(open) => {
              if (!mutating.current) setDeleteOpen(open);
            }}
          >
            <AlertDialogTrigger
              render={
                <Button
                  type="button"
                  variant="outline"
                  className="rounded-full"
                  disabled={pending}
                />
              }
            >
              Delete
            </AlertDialogTrigger>
            <AlertDialogContent size="sm">
              <AlertDialogHeader>
                <AlertDialogMedia className="bg-destructive/10 text-destructive dark:bg-destructive/20">
                  <Trash2Icon aria-hidden="true" />
                </AlertDialogMedia>
                <AlertDialogTitle>Delete alert?</AlertDialogTitle>
                <AlertDialogDescription>
                  This will permanently delete your alert for {alert.city}.
                </AlertDialogDescription>
              </AlertDialogHeader>
              <AlertDialogFooter>
                <AlertDialogCancel disabled={pending}>Cancel</AlertDialogCancel>
                <AlertDialogAction
                  type="button"
                  variant="destructive"
                  disabled={pending}
                  onClick={() =>
                    save(
                      () => deleteAlertAction(alert.id, tenantId),
                      "Alert deleted.",
                      () => setDeleteOpen(false),
                    )
                  }
                >
                  {pending ? "Deleting…" : "Delete"}
                </AlertDialogAction>
              </AlertDialogFooter>
            </AlertDialogContent>
          </AlertDialog>
          <Button
            type="button"
            variant="outline"
            className="rounded-full"
            disabled={pending}
            onClick={() =>
              save(
                () =>
                  updateAlertPreferencesAction(
                    alert.id,
                    { isActive: !alert.isActive },
                    tenantId,
                  ),
                alert.isActive ? "Alert paused." : "Alert resumed.",
              )
            }
          >
            {alert.isActive ? "Pause" : "Resume"}
          </Button>
        </div>
      </footer>
    </article>
  );
}
