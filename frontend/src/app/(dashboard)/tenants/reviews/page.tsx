import { Star } from "lucide-react";
import type { Metadata } from "next";
import PropertyThumbnail from "@/features/manager/components/property-thumbnail";
import type { TenantReview } from "@/features/reviews/schema";
import { getTenantReviews } from "@/features/reviews/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { requireUser } from "@/lib/session";
import { displayDate } from "../residences/residence-presentation";
import ResidenceReviewDialog from "../residences/residence-review-dialog";
import RemoveReviewDialog from "./remove-review-dialog";

export const metadata: Metadata = { title: "Reviews" };

const postedDate = new Intl.DateTimeFormat("en-US", {
  dateStyle: "medium",
  timeZone: "UTC",
});

interface ReviewCardProps {
  review: TenantReview;
  tenantId: string;
}

function ReviewCard({ review, tenantId }: ReviewCardProps) {
  return (
    <article className="border-border bg-card grid overflow-hidden rounded-2xl border shadow-(--dashboard-shadow) lg:grid-cols-[220px_minmax(0,1fr)]">
      <div className="bg-muted relative min-h-48">
        <PropertyThumbnail
          src={review.property.photoUrls[0]}
          sizes="(min-width: 1024px) 220px, 100vw"
        />
      </div>

      <div className="flex min-w-0 flex-col gap-3 p-5 sm:p-6">
        <div>
          <h3 className="font-(family-name:--dashboard-serif) text-[22px] leading-tight">
            {review.property.name}
          </h3>
          <p className="text-muted-foreground mt-1 text-sm">
            {[review.propertyAddress, review.propertyCity]
              .filter(Boolean)
              .join(", ")}
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-x-3 gap-y-1 text-sm">
          <span
            role="img"
            aria-label={`${review.rating} out of 5 stars`}
            className="text-primary inline-flex gap-0.5"
          >
            {Array.from({ length: 5 }, (_, index) => (
              <Star
                key={index}
                aria-hidden="true"
                className={
                  index < review.rating
                    ? "size-4 fill-current"
                    : "text-muted-foreground/50 size-4"
                }
              />
            ))}
          </span>
          <strong aria-hidden="true">{review.rating.toFixed(1)}</strong>
          {review.leaseStart && review.leaseEnd && (
            <span className="text-muted-foreground">
              Lease period {displayDate(review.leaseStart)} to{" "}
              {displayDate(review.leaseEnd)}
            </span>
          )}
        </div>

        {(review.title || review.message) && (
          <div>
            {review.title && (
              <p className="font-semibold wrap-break-word">{review.title}</p>
            )}
            {review.message && (
              <p className="text-muted-foreground mt-1 max-w-[64ch] text-sm leading-relaxed wrap-break-word whitespace-pre-wrap">
                {review.message}
              </p>
            )}
          </div>
        )}

        <footer className="border-border text-muted-foreground mt-auto flex flex-wrap items-center justify-between gap-3 border-t pt-3 text-sm">
          <span>
            Posted{" "}
            <time dateTime={review.createdOn}>
              {postedDate.format(new Date(review.createdOn))}
            </time>
          </span>
          <div className="flex flex-wrap gap-2">
            {review.canEdit && (
              <ResidenceReviewDialog
                propertyId={review.property.id}
                propertyName={review.property.name}
                tenantId={tenantId}
                initialReview={{
                  rating: review.rating,
                  title: review.title,
                  message: review.message,
                }}
              />
            )}
            <RemoveReviewDialog
              propertyId={review.property.id}
              propertyName={review.property.name}
              tenantId={tenantId}
            />
          </div>
        </footer>
      </div>
    </article>
  );
}

export default async function TenantReviewsPage() {
  const tenant = await requireUser(Role.Tenant);
  const reviews = await getTenantReviews();

  return (
    <div className="mx-auto max-w-4xl">
      <header className="border-border flex flex-wrap items-end justify-between gap-3 border-b pb-6">
        <h1>Reviews</h1>
        <p className="text-muted-foreground text-sm">
          {reviews.length} {reviews.length === 1 ? "review" : "reviews"}
        </p>
      </header>

      <section aria-labelledby="review-history" className="mt-8">
        <h2
          id="review-history"
          className="text-muted-foreground mb-3 text-xs font-semibold tracking-wider uppercase"
        >
          Review history
        </h2>
        {reviews.length > 0 ? (
          <ul className="grid gap-4">
            {reviews.map((review) => (
              <li key={review.property.id}>
                <ReviewCard review={review} tenantId={tenant.id} />
              </li>
            ))}
          </ul>
        ) : (
          <p className="text-muted-foreground text-sm">
            You have no reviews yet.
          </p>
        )}
      </section>
    </div>
  );
}
