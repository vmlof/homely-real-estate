import { Bath, Bed, Heart, House } from "lucide-react";
import Image from "next/image";
import Link from "next/link";
import { useState } from "react";
import { managerHouseImage } from "@/features/manager/presentation";
import { propertyTypeLabels } from "@/lib/constants";
import type { Property } from "@/types";
import styles from "./favorites.module.css";

const rent = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
  minimumFractionDigits: 0,
  maximumFractionDigits: 2,
});
const area = new Intl.NumberFormat("en-US");

interface FavoriteCardProps {
  property: Property;
  isRemoving: boolean;
  onRemove: () => void;
  onApply: () => void;
}

export default function FavoriteCard({
  property,
  isRemoving,
  onRemove,
  onApply,
}: FavoriteCardProps) {
  const [failedPhoto, setFailedPhoto] = useState<string>();
  const photo = property.photoUrls?.[0];
  const isRemote = Boolean(photo && /^https?:\/\//i.test(photo));
  const isLocal = photo?.startsWith("/") && !photo.startsWith("//");
  const usablePhoto = photo && photo !== failedPhoto && (isRemote || isLocal);
  const address = [property.location?.address, property.location?.city]
    .filter(Boolean)
    .join(", ");
  const reviews = property.numberOfReviews ?? 0;

  return (
    <li className={styles.card}>
      <div className={styles.media}>
        <Image
          src={usablePhoto ? photo : managerHouseImage}
          alt=""
          fill
          sizes="(max-width: 767px) 100vw, (max-width: 1100px) 50vw, 360px"
          unoptimized={Boolean(usablePhoto && isRemote)}
          onError={usablePhoto ? () => setFailedPhoto(photo) : undefined}
        />
        {(property.isPetsAllowed || property.isParkingIncluded) && (
          <ul className={styles.tags} aria-label="Amenities">
            {property.isPetsAllowed && <li>Pets allowed</li>}
            {property.isParkingIncluded && <li>Parking included</li>}
          </ul>
        )}
        <button
          className={styles.favorite}
          type="button"
          aria-label={`Remove ${property.name} from favorites`}
          onClick={onRemove}
          disabled={isRemoving}
        >
          <Heart size={18} fill="currentColor" aria-hidden="true" />
        </button>
      </div>

      <div className={styles.body}>
        <p className={styles.type}>
          {propertyTypeLabels[property.propertyType] ?? "Property"}
        </p>
        <h2>{property.name}</h2>
        {address && <p className={styles.address}>{address}</p>}
        <p className={styles.rating}>
          {reviews > 0 ? (
            <>
              {property.averageRating != null && (
                <>
                  <strong>{property.averageRating.toFixed(1)}</strong> ·{" "}
                </>
              )}
              {reviews} {reviews === 1 ? "review" : "reviews"}
            </>
          ) : (
            "No reviews yet"
          )}
        </p>

        <ul className={styles.facts} aria-label="Property features">
          <li>
            <Bed size={16} aria-hidden="true" /> {property.beds} bed
          </li>
          <li>
            <Bath size={16} aria-hidden="true" /> {property.baths} bath
          </li>
          <li>
            <House size={16} aria-hidden="true" />{" "}
            {area.format(property.squareFeet)} sq ft
          </li>
        </ul>

        <div className={styles.footer}>
          <p className={styles.price}>
            {rent.format(property.pricePerMonth)}
            <span>/mo</span>
          </p>
          <div className={styles.actions}>
            <Link
              className={styles.secondary}
              href={`/search/${property.id}`}
              aria-label={`Details for ${property.name}`}
            >
              Details
            </Link>
            <button
              className={styles.primary}
              type="button"
              onClick={onApply}
              aria-label={`Apply for ${property.name}`}
            >
              Apply
            </button>
          </div>
        </div>
      </div>
    </li>
  );
}
