"use client";

import { Dialog as DialogPrimitive } from "@base-ui/react/dialog";

import { useQueryClient } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import { useState, useTransition, type SubmitEvent } from "react";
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
import { managerInsightKeys } from "@/features/manager-insights/keys";
import { propertyKeys } from "@/features/properties/queries";
import { privateScope } from "@/lib/query/query-keys";
import type { SessionUser } from "@/lib/auth/auth-types";
import { decideTerminationAction } from "../actions";
import type {
  ManagerTerminationRequest,
  TerminationDecision,
} from "../schemas";
import RequestDetails, { formatTerminationDate } from "./request-details";

interface ManagerTerminationRequestsProps {
  requests: ManagerTerminationRequest[] | null;
  user: SessionUser;
}

export default function ManagerTerminationRequests({
  requests,
  user,
}: ManagerTerminationRequestsProps) {
  const router = useRouter();
  return (
    <section
      id="lease-termination-requests"
      aria-labelledby="termination-requests-heading"
      className="mt-8 grid scroll-mt-24 gap-4"
    >
      <h2 id="termination-requests-heading" className="text-xl font-semibold">
        Lease termination requests
      </h2>
      {requests === null && (
        <div className="flex flex-wrap items-center gap-3">
          <p role="alert" className="text-sm">
            Unable to load termination requests.
          </p>
          <Button variant="outline" onClick={() => router.refresh()}>
            Try again
          </Button>
        </div>
      )}
      {requests?.length === 0 && (
        <p className="text-muted-foreground text-sm">
          No termination requests yet.
        </p>
      )}
      {!!requests?.length && (
        <ul className="grid gap-4">
          {requests.map((row) => (
            <li
              key={row.request.id}
              id={`termination-request-${row.request.id}`}
              className="border-border bg-card scroll-mt-24 rounded-2xl border p-5"
            >
              <div className="mb-4 flex flex-wrap items-start justify-between gap-3">
                <div>
                  <h3 className="font-semibold">{row.propertyName}</h3>
                  <p className="text-muted-foreground text-sm">
                    {row.tenantName} · Lease ends{" "}
                    {formatTerminationDate(row.leaseEndDate)}
                  </p>
                </div>
                {row.request.status === "Pending" && (
                  <ReviewTerminationRequest row={row} user={user} />
                )}
              </div>
              <RequestDetails request={row.request} />
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}

interface ReviewTerminationRequestProps {
  row: ManagerTerminationRequest;
  user: SessionUser;
}

function ReviewTerminationRequest({
  row,
  user,
}: ReviewTerminationRequestProps) {
  const router = useRouter();
  const queryClient = useQueryClient();
  const [open, setOpen] = useState(false);
  const [error, setError] = useState("");
  const [isPending, startTransition] = useTransition();
  const { request, approvalWindow } = row;
  const suggested = request.requestedEndDate;
  const initialDate =
    approvalWindow &&
    suggested >= approvalWindow.min &&
    suggested <= approvalWindow.max
      ? suggested
      : approvalWindow?.min;

  function decide(decision: TerminationDecision) {
    if (isPending) return;
    setError("");
    startTransition(async () => {
      const result = await decideTerminationAction(
        request.id,
        user.id,
        decision,
      );
      if (!result.ok) {
        setError(result.error);
        if (result.conflict) {
          toast.error(result.error);
          router.refresh();
        }
        return;
      }

      setOpen(false);
      if (decision.kind === "approve") {
        void queryClient.invalidateQueries({
          queryKey: managerInsightKeys.portfolio(user),
        });
        void queryClient.invalidateQueries({
          queryKey: managerInsightKeys.listingHealth(user),
        });
        void queryClient.invalidateQueries({
          queryKey: [...privateScope(user), "properties"],
        });
        void queryClient.invalidateQueries({ queryKey: propertyKeys.lists() });
        void queryClient.invalidateQueries({
          queryKey: propertyKeys.details(),
        });
        toast.success("Termination request approved.");
      } else {
        toast.success("Termination request denied.");
      }
      router.refresh();
    });
  }

  function approve(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!approvalWindow) return;
    const value = new FormData(event.currentTarget).get("endDate");
    if (typeof value === "string") decide({ kind: "approve", endDate: value });
  }

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen) => {
        if (isPending) return;
        setError("");
        setOpen(nextOpen);
      }}
    >
      <DialogPrimitive.Trigger render={<Button variant="outline" />}>
        Review request
      </DialogPrimitive.Trigger>
      <DialogContent
        showCloseButton={!isPending}
        className="max-h-[85dvh] overflow-y-auto"
      >
        <DialogHeader>
          <DialogTitle>Review termination request</DialogTitle>
          <DialogDescription>
            {approvalWindow
              ? "Approval changes the last day of this lease."
              : "This lease has no remaining days eligible for early termination. You can still deny the request."}
          </DialogDescription>
        </DialogHeader>
        <RequestDetails request={request} />
        <form className="grid gap-4" onSubmit={approve}>
          {approvalWindow && (
            <label className="grid gap-2 text-sm font-medium">
              Last day of the lease
              <Input
                name="endDate"
                type="date"
                defaultValue={initialDate}
                min={approvalWindow.min}
                max={approvalWindow.max}
                disabled={isPending}
                required
              />
            </label>
          )}
          {error && (
            <p role="alert" className="text-destructive text-sm">
              {error}
            </p>
          )}
          <div className="flex flex-wrap justify-end gap-2">
            <Button
              type="button"
              variant="outline"
              disabled={isPending}
              onClick={() => decide({ kind: "deny" })}
            >
              Deny request
            </Button>
            {approvalWindow && (
              <Button type="submit" disabled={isPending}>
                Approve request
              </Button>
            )}
          </div>
          {isPending && (
            <p role="status" className="text-muted-foreground text-sm">
              Saving decision…
            </p>
          )}
        </form>
      </DialogContent>
    </Dialog>
  );
}
