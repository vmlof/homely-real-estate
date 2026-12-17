import { ArrowUpRight } from "lucide-react";
import Link from "next/link";
import PropertyThumbnail from "@/features/manager/components/property-thumbnail";
import { managerRent } from "@/features/manager/presentation";
import type { Property } from "@/types";
import styles from "../manager.module.css";

interface Props {
  property: Property;
  eager: boolean;
}

export default function ManagerPropertyRow({ property, eager }: Props) {
  return (
    <li>
      <Link
        href={`/managers/properties/${property.id}`}
        className={styles.propertyRow}
      >
        <span className={styles.propertyThumbnail}>
          <PropertyThumbnail src={property.photoUrls?.[0]} eager={eager} />
        </span>
        <div className={styles.propertyName}>
          <h3>{property.name}</h3>
          <p>
            {[property.location?.address, property.location?.city]
              .filter(Boolean)
              .join(" · ")}
          </p>
          <p>
            {property.beds} beds · {property.baths} baths ·{" "}
            {property.squareFeet} sq ft
            {property.averageRating != null &&
              ` · ${property.averageRating.toFixed(1)} (${property.numberOfReviews ?? 0} reviews)`}
          </p>
        </div>
        <p className={styles.propertyPrice}>
          {managerRent.format(property.pricePerMonth)}
          <span> / month</span>
        </p>
        <span className={styles.propertyFeatures}>
          {[
            property.isParkingIncluded && "Parking",
            property.isPetsAllowed && "Pets allowed",
          ]
            .filter(Boolean)
            .map((feature) => (
              <span key={String(feature)} className={styles.status}>
                {feature}
              </span>
            ))}
        </span>
        <ArrowUpRight
          size={16}
          className={styles.propertyArrow}
          aria-hidden="true"
        />
      </Link>
    </li>
  );
}
