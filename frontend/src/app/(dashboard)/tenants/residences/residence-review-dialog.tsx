"use client";

import { Dialog as DialogPrimitive } from "@base-ui/react/dialog";
import { useQueryClient } from "@tanstack/react-query";
import { Pencil, Star } from "lucide-react";
import { useId, useRef, useState, useTransition } from "react";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Textarea } from "@/components/ui/textarea";
import { submitResidenceReview } from "@/features/residences/actions";
import {
  residenceReviewSchema,
  reviewMessageMax,
  reviewMessageMin,
  reviewTitleMax,
} from "@/features/residences/review-schema";
import { Input } from "@/components/ui/input";
import { propertyKeys } from "@/features/properties/queries";
import { updateTenantReview } from "@/features/reviews/actions";
import type { OwnReview } from "@/features/reviews/schema";

interface ReviewDialogProps {
  propertyId: number;
  propertyName: string;
  tenantId: string;
  initialReview?: Pick<OwnReview, "rating" | "title" | "message">;
}

export default function ResidenceReviewDialog({
  propertyId,
  propertyName,
  tenantId,
  initialReview,
}: ReviewDialogProps) {
  const isEditing = initialReview !== undefined;
  const queryClient = useQueryClient();
  const container = useRef<HTMLDivElement>(null);
  const fieldId = useId();
  const [open, setOpen] = useState(false);
  const [isSubmitting, startTransition] = useTransition();
  const [rating, setRating] = useState(0);
  const [title, setTitle] = useState("");
  const [message, setMessage] = useState("");
  const [error, setError] = useState<string>();
  const [confirmation, setConfirmation] = useState<string>();

  function submit(event: React.SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    if (isSubmitting) return;

    const review = residenceReviewSchema.safeParse({
      title,
      rating,
      message,
    });

    if (!review.success) {
      setError(review.error.issues[0].message);
      return;
    }

    setError(undefined);
    startTransition(async () => {
      try {
        if (isEditing) {
          const result = await updateTenantReview(
            propertyId,
            review.data,
            tenantId,
          );
          if (!result.ok) {
            setError(result.error);
            return;
          }

          void queryClient.invalidateQueries({
            queryKey: propertyKeys.reviews(propertyId),
          });
          setOpen(false);
          toast.success("Review updated.");
          return;
        }

        const result = await submitResidenceReview(
          propertyId,
          review.data,
          tenantId,
        );
        if (!result.ok) {
          setError(result.error);
          return;
        }

        if (!result.alreadyReviewed) {
          void queryClient.invalidateQueries({
            queryKey: propertyKeys.reviews(propertyId),
          });
        }
        setConfirmation(
          result.alreadyReviewed
            ? "You have already reviewed this property."
            : "Your review has been submitted.",
        );
        setRating(0);
        setMessage("");
      } catch {
        setError("We couldn’t save your review. Please try again.");
      }
    });
  }

  return (
    <div ref={container}>
      <Dialog
        open={open}
        onOpenChange={(nextOpen, details) => {
          if (!nextOpen && isSubmitting) {
            details.cancel();
            return;
          }

          if (nextOpen) {
            setRating(initialReview?.rating ?? 0);
            setTitle(initialReview?.title ?? "");
            setMessage(initialReview?.message ?? "");
            setError(undefined);
            setConfirmation(undefined);
          }
          setOpen(nextOpen);
        }}
      >
        <DialogPrimitive.Trigger
          render={
            isEditing ? (
              <Button
                variant="outline"
                size="sm"
                className="rounded-full px-3"
              />
            ) : (
              <Button size="lg" className="rounded-full px-4" />
            )
          }
        >
          {isEditing ? (
            <>
              <Pencil aria-hidden="true" />
              Edit<span className="sr-only"> review for {propertyName}</span>
            </>
          ) : (
            "Write a review"
          )}
        </DialogPrimitive.Trigger>
        <DialogContent
          container={container}
          showCloseButton={!isSubmitting}
          className="max-h-[calc(100dvh-2rem)] gap-5 overflow-y-auto p-5 duration-250 ease-out motion-reduce:animate-none sm:max-w-lg sm:p-7"
        >
          <DialogHeader className="pr-7">
            <DialogTitle className="font-(family-name:--dashboard-serif) text-2xl leading-tight font-normal">
              {isEditing
                ? `Edit review for ${propertyName}`
                : `Review ${propertyName}`}
            </DialogTitle>
            <DialogDescription>
              {isEditing
                ? "Update your rating, title, or review."
                : "Share what it was like to live here."}
            </DialogDescription>
          </DialogHeader>

          {confirmation ? (
            <div className="grid gap-4">
              <p
                role="status"
                className="bg-accent text-accent-foreground rounded-lg p-3"
              >
                {confirmation}
              </p>
              <DialogPrimitive.Close
                render={<Button className="justify-self-end" />}
              >
                Done
              </DialogPrimitive.Close>
            </div>
          ) : (
            <form onSubmit={submit} className="grid gap-5">
              <div className="grid gap-2">
                <label htmlFor={`${fieldId}-title`} className="font-semibold">
                  Title
                </label>
                <Input
                  id={`${fieldId}-title`}
                  value={title}
                  onChange={(event) => setTitle(event.target.value)}
                  placeholder="Summarize your experience"
                  maxLength={reviewTitleMax}
                  required={!isEditing}
                  readOnly={isSubmitting}
                />
              </div>

              <fieldset disabled={isSubmitting} className="min-w-0">
                <legend className="mb-2 font-semibold">Overall rating</legend>
                <div className="flex flex-wrap gap-2">
                  {[1, 2, 3, 4, 5].map((stars) => (
                    <label key={stars}>
                      <input
                        type="radio"
                        name="rating"
                        value={stars}
                        checked={rating === stars}
                        onChange={() => setRating(stars)}
                        required
                        className="peer sr-only"
                      />
                      <span className="border-border peer-checked:border-primary peer-checked:bg-accent peer-focus-visible:ring-ring inline-flex cursor-pointer items-center gap-1.5 rounded-lg border px-3 py-2 peer-focus-visible:ring-2">
                        <Star
                          className="text-primary size-4 fill-current"
                          aria-hidden="true"
                        />
                        {stars}
                        <span className="sr-only">
                          {" "}
                          {stars === 1 ? "star" : "stars"}
                        </span>
                      </span>
                    </label>
                  ))}
                </div>
              </fieldset>

              <div className="grid gap-2">
                <label htmlFor={fieldId} className="font-semibold">
                  Your review
                </label>
                <Textarea
                  id={fieldId}
                  value={message}
                  onChange={(event) => setMessage(event.target.value)}
                  className="min-h-28 resize-y"
                  aria-describedby={`${fieldId}-hint`}
                  minLength={reviewMessageMin}
                  maxLength={reviewMessageMax}
                  required
                  readOnly={isSubmitting}
                />
                <div
                  id={`${fieldId}-hint`}
                  className="text-muted-foreground flex flex-wrap justify-between gap-1 text-xs"
                >
                  <span>At least {reviewMessageMin} characters.</span>
                  <span>
                    {message.length} / {reviewMessageMax}
                  </span>
                </div>
              </div>

              {error && (
                <p role="alert" className="text-destructive text-sm">
                  {error}
                </p>
              )}
              <div className="flex flex-wrap justify-end gap-2">
                <DialogPrimitive.Close
                  render={<Button variant="outline" disabled={isSubmitting} />}
                >
                  Cancel
                </DialogPrimitive.Close>
                <Button type="submit" disabled={isSubmitting}>
                  {isSubmitting
                    ? "Saving…"
                    : isEditing
                      ? "Save changes"
                      : "Submit review"}
                </Button>
              </div>
            </form>
          )}
        </DialogContent>
      </Dialog>
    </div>
  );
}
