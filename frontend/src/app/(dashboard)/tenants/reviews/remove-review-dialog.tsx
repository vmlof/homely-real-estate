"use client";

import { Dialog as DialogPrimitive } from "@base-ui/react/dialog";
import { useQueryClient } from "@tanstack/react-query";
import { Trash2 } from "lucide-react";
import { useState, useTransition } from "react";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { removeTenantReview } from "@/features/reviews/actions";
import { propertyKeys } from "@/features/properties/queries";

export default function RemoveReviewDialog({
  propertyId,
  propertyName,
  tenantId,
}: {
  propertyId: number;
  propertyName: string;
  tenantId: string;
}) {
  const queryClient = useQueryClient();
  const [open, setOpen] = useState(false);
  const [error, setError] = useState<string>();
  const [isRemoving, startTransition] = useTransition();

  function removeReview() {
    if (isRemoving) return;

    setError(undefined);
    startTransition(async () => {
      try {
        const result = await removeTenantReview(propertyId, tenantId);
        if (!result.ok) {
          setError(result.error);
          return;
        }

        void queryClient.invalidateQueries({
          queryKey: propertyKeys.reviews(propertyId),
        });
        setOpen(false);
        toast.success("Review removed.");
      } catch {
        setError("We couldn’t remove your review. Please try again.");
      }
    });
  }

  return (
    <Dialog
      open={open}
      onOpenChange={(nextOpen, details) => {
        if (!nextOpen && isRemoving) {
          details.cancel();
          return;
        }

        if (nextOpen) setError(undefined);
        setOpen(nextOpen);
      }}
    >
      <DialogPrimitive.Trigger
        render={
          <Button
            variant="destructive"
            size="sm"
            className="rounded-full px-3"
          />
        }
      >
        <Trash2 aria-hidden="true" />
        Remove<span className="sr-only"> review for {propertyName}</span>
      </DialogPrimitive.Trigger>
      <DialogContent showCloseButton={false} className="p-5">
        <DialogHeader>
          <DialogTitle>Remove review?</DialogTitle>
          <DialogDescription>
            Your review for {propertyName} will be permanently removed.
          </DialogDescription>
        </DialogHeader>
        {error && (
          <p role="alert" className="text-destructive">
            {error}
          </p>
        )}
        <div className="flex justify-end gap-2">
          <DialogPrimitive.Close
            render={<Button variant="outline" disabled={isRemoving} />}
          >
            Cancel
          </DialogPrimitive.Close>
          <Button
            variant="destructive"
            onClick={removeReview}
            disabled={isRemoving}
          >
            {isRemoving ? "Removing…" : "Remove review"}
          </Button>
        </div>
      </DialogContent>
    </Dialog>
  );
}
