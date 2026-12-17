"use client";

import { Dialog as DialogPrimitive } from "@base-ui/react/dialog";

import { useId, useState, useTransition, type SubmitEvent } from "react";
import { useRouter } from "next/navigation";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { createTerminationAction } from "../actions";
import type { TenantTermination } from "../schemas";
import RequestDetails from "./request-details";

interface TenantTerminationSectionProps {
  data: TenantTermination | null;
  leaseId: number;
  tenantId: string;
}

export default function TenantTerminationSection({
  data,
  leaseId,
  tenantId,
}: TenantTerminationSectionProps) {
  const id = useId();
  const router = useRouter();
  const [open, setOpen] = useState(false);
  const [error, setError] = useState("");
  const [isPending, startTransition] = useTransition();
  const requestWindow = data?.requestWindow;

  function submit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    if (isPending) return;
    const form = new FormData(event.currentTarget);
    setError("");

    startTransition(async () => {
      const result = await createTerminationAction(leaseId, tenantId, {
        requestedEndDate: form.get("requestedEndDate"),
        message: form.get("message"),
      });
      if (!result.ok) {
        setError(result.error);
        if (result.conflict) {
          toast.error(result.error);
          router.refresh();
        }
        return;
      }

      setOpen(false);
      toast.success("Termination request sent.");
      router.refresh();
    });
  }

  return (
    <section
      aria-labelledby={id}
      className="border-border bg-card mt-6 grid gap-4 rounded-2xl border p-5 sm:p-7"
    >
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h2 id={id} className="text-xl font-semibold">
          Lease termination requests
        </h2>
        {requestWindow && (
          <Dialog
            open={open}
            onOpenChange={(nextOpen) => {
              if (isPending) return;
              setError("");
              setOpen(nextOpen);
            }}
          >
            <DialogPrimitive.Trigger render={<Button variant="outline" />}>
              Request early termination
            </DialogPrimitive.Trigger>
            <DialogContent
              showCloseButton={!isPending}
              className="max-h-[85dvh] overflow-y-auto"
            >
              <DialogHeader>
                <DialogTitle>Request early termination</DialogTitle>
                <DialogDescription>
                  Your lease stays in effect while the manager reviews your
                  request.
                </DialogDescription>
              </DialogHeader>
              <form className="grid gap-4" onSubmit={submit}>
                <label className="grid gap-2 text-sm font-medium">
                  Requested last day
                  <Input
                    name="requestedEndDate"
                    type="date"
                    min={requestWindow.min}
                    max={requestWindow.max}
                    required
                    disabled={isPending}
                  />
                </label>
                <label className="grid gap-2 text-sm font-medium">
                  Message (optional)
                  <Textarea
                    name="message"
                    maxLength={1000}
                    disabled={isPending}
                  />
                </label>
                {error && (
                  <p role="alert" className="text-destructive text-sm">
                    {error}
                  </p>
                )}
                <Button type="submit" disabled={isPending}>
                  {isPending ? "Sending…" : "Send request"}
                </Button>
              </form>
            </DialogContent>
          </Dialog>
        )}
      </div>

      {data === null && (
        <div className="flex flex-wrap items-center gap-3">
          <p role="alert" className="text-sm">
            Unable to load termination requests.
          </p>
          <Button variant="outline" onClick={() => router.refresh()}>
            Try again
          </Button>
        </div>
      )}
      {data?.history.length === 0 && (
        <p className="text-muted-foreground text-sm">
          No termination requests yet.
        </p>
      )}
      {!!data?.history.length && (
        <ul className="grid gap-3">
          {data.history.map((request) => (
            <li
              key={request.id}
              className="border-border rounded-xl border p-4"
            >
              <RequestDetails request={request} />
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}
