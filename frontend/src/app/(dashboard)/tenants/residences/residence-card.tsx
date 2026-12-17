import { Download, MapPin } from "lucide-react";
import Link from "next/link";
import { Button } from "@/components/ui/button";
import PropertyThumbnail from "@/features/manager/components/property-thumbnail";
import type { Residence } from "@/features/residences/schema";
import { displayDate, leaseStatusStyles, usd } from "./residence-presentation";
import ResidenceReviewDialog from "./residence-review-dialog";

interface ResidenceCardProps {
  residence: Residence;
  tenantId: string;
  detail?: boolean;
}

export default function ResidenceCard({
  residence,
  tenantId,
  detail = false,
}: ResidenceCardProps) {
  const { property, status } = residence;
  const { address, city, country } = property.location;
  const headingId = `residence-${residence.leaseId}`;
  const Heading = detail ? "h1" : "h3";

  return (
    <article
      aria-labelledby={headingId}
      className="border-border bg-card grid overflow-hidden rounded-2xl border shadow-(--dashboard-shadow) lg:grid-cols-[minmax(240px,32%)_minmax(0,1fr)]"
    >
      <div className="bg-muted relative min-h-52 lg:min-h-full">
        <PropertyThumbnail
          src={property.photoUrls[0]}
          eager={detail}
          sizes="(min-width: 1024px) 320px, (min-width: 768px) 70vw, 100vw"
        />
        {property.isPetsAllowed && (
          <span className="bg-card text-foreground absolute top-3 left-3 rounded-full px-3 py-1 text-xs font-semibold">
            Pets allowed
          </span>
        )}
      </div>

      <div className="grid min-w-0 gap-5 p-5 sm:p-7">
        <div className="flex flex-wrap items-start justify-between gap-3">
          <div className="min-w-0">
            <Heading
              id={headingId}
              className="font-(family-name:--dashboard-serif) text-[26px] leading-tight font-normal wrap-break-word"
            >
              {property.name}
            </Heading>
            <p className="text-muted-foreground mt-1 flex items-start gap-1.5 text-sm">
              <MapPin
                className="text-primary mt-0.5 size-4 shrink-0"
                aria-hidden="true"
              />
              <span>{[address, city, country].filter(Boolean).join(", ")}</span>
            </p>
          </div>
          <span
            className={`rounded-full px-3 py-1 text-xs font-semibold ${leaseStatusStyles[status]}`}
          >
            {status} lease
          </span>
        </div>

        <dl className="border-border [&_dt]:text-muted-foreground grid gap-x-5 gap-y-4 border-y py-4 sm:grid-cols-2 [&_dd]:mt-1 [&_dd]:text-sm [&_dt]:text-xs [&_dt]:font-semibold [&_dt]:tracking-wide [&_dt]:uppercase">
          <div>
            <dt>Lease period</dt>
            <dd>
              {displayDate(residence.startDate)} to{" "}
              {displayDate(residence.endDate)}
            </dd>
          </div>
          <div>
            <dt>Monthly rent</dt>
            <dd>
              <span className="font-(family-name:--dashboard-serif) text-xl">
                {usd.format(residence.monthlyRent)}
              </span>
            </dd>
          </div>
          <div>
            <dt>Home</dt>
            <dd>
              {property.beds} {property.beds === 1 ? "bedroom" : "bedrooms"},{" "}
              {property.baths} {property.baths === 1 ? "bathroom" : "bathrooms"}
              , {property.squareFeet.toLocaleString("en-US")} sq ft
            </dd>
          </div>
        </dl>

        <div className="flex flex-wrap items-center justify-end gap-3">
          {!detail && (
            <div className="text-primary mr-auto flex flex-wrap items-center gap-x-4 text-sm font-semibold underline-offset-4">
              <Link
                href={`/tenants/residences/${residence.leaseId}`}
                className="inline-flex min-h-9 items-center hover:underline"
              >
                Lease details
              </Link>
            </div>
          )}
          <Button
            variant="outline"
            size="lg"
            disabled
            className="rounded-full px-4"
            aria-label="Download lease (file unavailable)"
          >
            <Download aria-hidden="true" />
            Download lease
          </Button>
          {residence.status === "Active" && (
            <Link
              href={`/tenants/expenses?leaseId=${residence.leaseId}`}
              className="text-primary inline-flex min-h-9 items-center px-2 text-sm font-semibold underline-offset-4 hover:underline"
            >
              Estimate costs
            </Link>
          )}
          {residence.canWriteReview && (
            <ResidenceReviewDialog
              propertyId={property.id}
              propertyName={property.name}
              tenantId={tenantId}
            />
          )}
        </div>
      </div>
    </article>
  );
}
