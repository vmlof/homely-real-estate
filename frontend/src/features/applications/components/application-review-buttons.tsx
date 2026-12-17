"use client";

import { Dialog as DialogPrimitive } from "@base-ui/react/dialog";
import { useId, useState, type SubmitEvent } from "react";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import type { SessionUser } from "@/lib/auth/auth-types";
import { ApplicationDecision } from "../decisions";
import { useReviewApplicationMutation } from "../mutations";
import { approvalTermsSchema, type ApprovalTerms } from "../schema";
import ApplicationMessage from "./application-message";

interface ReviewButtonsProps {
  applicationId: number;
  preferredMoveInDate: string | null;
  requestedLeaseMonths?: number | null;
  applicantMessage: string | null;
  user: SessionUser;
}

function inclusiveLeaseEnd({ startDate, durationMonths }: ApprovalTerms) {
  const end = new Date(`${startDate}T00:00:00Z`);
  const startDay = end.getUTCDate();
  end.setUTCMonth(end.getUTCMonth() + durationMonths, 1);
  const lastDay = new Date(end);
  lastDay.setUTCMonth(end.getUTCMonth() + 1, 0);
  end.setUTCDate(Math.min(startDay, lastDay.getUTCDate()) - 1);

  return new Intl.DateTimeFormat("en-US", {
    dateStyle: "medium",
    timeZone: "UTC",
  }).format(end);
}

export default function ApplicationReviewButtons({
  applicationId,
  preferredMoveInDate,
  requestedLeaseMonths,
  applicantMessage,
  user,
}: ReviewButtonsProps) {
  const review = useReviewApplicationMutation(applicationId, user);
  const fieldId = useId();
  const [open, setOpen] = useState(false);
  const [today, setToday] = useState("");
  const [startDate, setStartDate] = useState("");
  const [durationMonths, setDurationMonths] = useState("12");
  const terms = approvalTermsSchema.safeParse({
    startDate,
    durationMonths: Number(durationMonths),
  });
  const validStartDate = terms.success && terms.data.startDate >= today;
  const disabled = review.isPending || review.isSuccess;

  function approve(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!terms.success || !validStartDate || disabled) return;

    review.mutate(
      { kind: ApplicationDecision.Approve, terms: terms.data },
      { onSuccess: () => setOpen(false) },
    );
  }

  return (
    <>
      <Dialog
        open={open}
        onOpenChange={(nextOpen, details) => {
          if (review.isPending) {
            details.cancel();
            return;
          }
          if (nextOpen) {
            const currentDate = new Date().toISOString().slice(0, 10);
            setToday(currentDate);
            setStartDate(
              preferredMoveInDate && preferredMoveInDate >= currentDate
                ? preferredMoveInDate
                : currentDate,
            );
            setDurationMonths(String(requestedLeaseMonths ?? 12));
            review.reset();
          }
          setOpen(nextOpen);
        }}
      >
        <DialogPrimitive.Trigger
          render={<Button type="button" disabled={disabled} />}
        >
          Approve application
        </DialogPrimitive.Trigger>
        <DialogContent
          showCloseButton={!review.isPending}
          className="max-h-[85dvh] overflow-y-auto"
        >
          <DialogHeader>
            <DialogTitle>Approve application</DialogTitle>
            <DialogDescription>
              Set the lease dates before approving.
            </DialogDescription>
          </DialogHeader>
          <ApplicationMessage message={applicantMessage} />
          <form onSubmit={approve} className="grid gap-4">
            <div className="grid gap-2">
              <label htmlFor={`${fieldId}-start`}>Lease begins</label>
              <Input
                id={`${fieldId}-start`}
                type="date"
                min={today}
                value={startDate}
                onChange={(event) => setStartDate(event.target.value)}
                readOnly={review.isPending}
                required
              />
            </div>
            <div className="grid gap-2">
              <label htmlFor={`${fieldId}-duration`}>Duration in months</label>
              <Input
                id={`${fieldId}-duration`}
                type="number"
                min={1}
                step={1}
                value={durationMonths}
                onChange={(event) => setDurationMonths(event.target.value)}
                readOnly={review.isPending || requestedLeaseMonths != null}
                required
              />
            </div>
            {terms.success && validStartDate && (
              <p>
                Lease ends <strong>{inclusiveLeaseEnd(terms.data)}</strong>
              </p>
            )}
            {!terms.success && startDate && durationMonths && (
              <p className="text-destructive">
                {terms.error.issues[0].message}
              </p>
            )}
            {review.isError &&
              review.variables?.kind === ApplicationDecision.Approve && (
                <p role="alert" className="text-destructive">
                  {review.error.message}
                </p>
              )}
            <div className="flex justify-end gap-2">
              <DialogPrimitive.Close
                render={
                  <Button
                    type="button"
                    variant="outline"
                    disabled={review.isPending}
                  />
                }
              >
                Cancel
              </DialogPrimitive.Close>
              <Button type="submit" disabled={disabled || !validStartDate}>
                {review.isPending ? "Approving…" : "Approve and create lease"}
              </Button>
            </div>
          </form>
        </DialogContent>
      </Dialog>
      <Button
        type="button"
        variant="destructive"
        disabled={disabled}
        onClick={() => review.mutate({ kind: ApplicationDecision.Deny })}
      >
        {review.isPending && review.variables?.kind === ApplicationDecision.Deny
          ? "Denying…"
          : "Deny application"}
      </Button>
      {review.isError &&
        review.variables?.kind === ApplicationDecision.Deny && (
          <p role="alert" className="mt-1 text-sm text-red-700">
            {review.error.message}
          </p>
        )}
    </>
  );
}
