"use client";

import Link from "next/link";
import { ArrowLeft, Heart, Share2 } from "lucide-react";
import { useParams, useRouter } from "next/navigation";
import ImagePreviews from "@/features/properties/components/details/ImagePreviews";
import PropertyOverview from "@/features/properties/components/details/PropertyOverview";
import PropertyDetails from "@/features/properties/components/details/PropertyDetails";
import PropertyLocation from "@/features/properties/components/details/PropertyLocation";
import PropertyReviews from "@/features/properties/components/details/PropertyReviews";
import { useState } from "react";
import LeaseApplicationCard from "@/features/properties/components/details/LeaseApplicationCard";
import ApplicationModal from "@/features/properties/components/details/ApplicationModal";
import { useProperty, usePropertyReviews } from "@/features/properties/queries";
import {
  getLeaseOffers,
  type LeaseOffer,
} from "@/features/properties/lease-offers";
import { useSession } from "@/features/auth/queries";
import { useFavorites } from "@/features/favorites/queries";
import { useToggleFavoriteMutation } from "@/features/favorites/mutations";
import { isApiError } from "@/lib/http/api-error";
import { toast } from "sonner";
import type { Property } from "@/types";
import styles from "@/features/properties/components/details/listing.module.css";

export default function SingleListing() {
  const { id } = useParams<{ id: string }>();
  const { data: property, error, isError, refetch } = useProperty(id);

  if (isApiError(error) && error.isNotFound) {
    return (
      <main
        className={`${styles.shell} ${styles.page} ${styles.status}`}
        data-property-details
      >
        <h1>Property not found</h1>
        <Link className={styles.textLink} href="/search">
          Back to search
        </Link>
      </main>
    );
  }

  if (!property) {
    return (
      <main
        className={`${styles.shell} ${styles.page} ${styles.status}`}
        data-property-details
      >
        {isError ? (
          <>
            <h1>Unable to load this property</h1>
            <button
              className={styles.primary}
              type="button"
              onClick={() => void refetch()}
            >
              Try again
            </button>
          </>
        ) : (
          <p role="status">Loading property details…</p>
        )}
      </main>
    );
  }

  return <PropertyListing key={property.id} property={property} />;
}

interface PropertyListingProps {
  property: Property;
}

function PropertyListing({ property }: PropertyListingProps) {
  const router = useRouter();
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [moveInDate, setMoveInDate] = useState("");
  const [term, setTerm] = useState<LeaseOffer["months"]>();
  const reviews = usePropertyReviews(property.id);
  const session = useSession();
  const favorites = useFavorites();
  const favorite = useToggleFavoriteMutation();
  const saved = favorites.data?.some(({ id }) => id === property.id) ?? false;
  const canSave = !session.data?.user || favorites.isTenant;
  const offers = getLeaseOffers(property);
  const offer = offers.find(({ months }) => months === term) ?? offers[0];

  async function share() {
    try {
      await navigator.clipboard.writeText(window.location.href);
      toast.success("Property link copied.");
    } catch {
      toast.error("Unable to copy the property link.");
    }
  }

  function save() {
    if (!favorites.isTenant) {
      router.push(
        `/login?returnTo=${encodeURIComponent(`/search/${property.id}`)}`,
      );
      return;
    }
    favorite.toggle({ propertyId: property.id, isFavorite: !saved });
  }

  return (
    <main className={styles.shell} data-property-details>
      <div className={styles.page}>
        <div className={styles.toolbar}>
          <Link className={styles.textLink} href="/search">
            <ArrowLeft size={14} aria-hidden /> Back to search results
          </Link>
          <div className={styles.toolbarActions}>
            <button
              type="button"
              className={styles.outline}
              onClick={() => void share()}
            >
              <Share2 size={15} aria-hidden /> Share
            </button>
            {canSave && (
              <button
                type="button"
                className={styles.outline}
                aria-pressed={saved}
                disabled={
                  session.isPending ||
                  session.isError ||
                  favorite.isPending ||
                  (favorites.isTenant && !favorites.data)
                }
                onClick={save}
              >
                <Heart
                  size={15}
                  fill={saved ? "currentColor" : "none"}
                  aria-hidden
                />
                {saved ? "Saved" : "Save"}
              </button>
            )}
          </div>
        </div>
        {favorite.isError && (
          <p role="alert">Unable to update this favorite. Please try again.</p>
        )}
        <section aria-label="Property overview and photos">
          <PropertyOverview
            property={property}
            rent={offer?.monthlyRent ?? property.pricePerMonth}
            reviewSummary={reviews.data?.summary}
          />
          <ImagePreviews
            images={property.photoUrls ?? []}
            propertyName={property.name}
          />
        </section>

        <section
          className={styles.layout}
          aria-label="Property details and rental application"
        >
          <div className={styles.sections}>
            <PropertyDetails property={property} leaseMonths={offer?.months} />
            <PropertyReviews
              data={reviews.data}
              isError={reviews.isError}
              onRetry={() => void reviews.refetch()}
            />
          </div>
          <LeaseApplicationCard
            property={property}
            offers={offers}
            offer={offer}
            moveInDate={moveInDate}
            onMoveInDateChange={setMoveInDate}
            onTermChange={setTerm}
            onOpenModal={() => setIsModalOpen(true)}
          />
        </section>
        <PropertyLocation
          location={property.location}
          propertyName={property.name}
        />
      </div>

      {isModalOpen && (
        <ApplicationModal
          onClose={() => setIsModalOpen(false)}
          property={property}
          initialSelection={{ term: offer?.months, moveInDate }}
        />
      )}
    </main>
  );
}
