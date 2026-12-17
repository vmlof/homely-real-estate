import { HelpCircle, PawPrint } from "lucide-react";
import { AmenityEnum, AmenityIcons, HighlightIcons } from "@/lib/constants";
import { formatEnumString } from "@/lib/utils";
import type { Property } from "@/types";
import type { LeaseOffer } from "../../lease-offers";
import styles from "./listing.module.css";

const numberFormat = new Intl.NumberFormat("en-US");

interface PropertyDetailsProps {
  property: Property;
  leaseMonths?: LeaseOffer["months"];
}

export default function PropertyDetails({
  property,
  leaseMonths,
}: PropertyDetailsProps) {
  const description = property.description || "No description provided.";
  const previewEnd =
    description.length > 420 ? description.lastIndexOf(" ", 420) : -1;
  const amenities: AmenityEnum[] = property.amenities.filter(
    (amenity) => amenity !== AmenityEnum.PetsAllowed,
  );
  if (property.isPetsAllowed) amenities.push(AmenityEnum.PetsAllowed);
  const features = [
    ...amenities.map((key) => ({ key, Icon: AmenityIcons[key] })),
    ...property.highLights
      .filter(
        (key) => !property.amenities.some((amenity) => String(amenity) === key),
      )
      .map((key) => ({ key, Icon: HighlightIcons[key] })),
  ];

  return (
    <>
      <dl className={styles.stats}>
        <div>
          <dt>Bedrooms</dt>
          <dd>
            {property.beds} {property.beds === 1 ? "Bed" : "Beds"}
          </dd>
        </div>
        <div>
          <dt>Bathrooms</dt>
          <dd>
            {property.baths} {property.baths === 1 ? "Bath" : "Baths"}
          </dd>
        </div>
        <div>
          <dt>Floor Area</dt>
          <dd>{numberFormat.format(property.squareFeet)} ft²</dd>
        </div>
        {leaseMonths && (
          <div>
            <dt>Term</dt>
            <dd>{leaseMonths}-Mo Lease</dd>
          </div>
        )}
        <div>
          <dt>Parking</dt>
          <dd>{property.isParkingIncluded ? "Included" : "Not included"}</dd>
        </div>
      </dl>
      <section className={styles.section} aria-labelledby="about">
        <h2 id="about">About this property</h2>
        <p className={styles.description}>
          {previewEnd > 0 ? description.slice(0, previewEnd) : description}
        </p>
        {previewEnd > 0 && (
          <details className={styles.readMore}>
            <summary>
              <span>Read more</span>
              <span>Read less</span>
            </summary>
            <p className={styles.description}>
              {description.slice(previewEnd).trimStart()}
            </p>
          </details>
        )}
      </section>
      <section className={styles.section} aria-labelledby="amenities">
        <h2 id="amenities">Amenities &amp; features</h2>
        <ul className={styles.tiles}>
          {features.map(({ key, Icon = HelpCircle }) => (
            <li className={styles.tile} key={key}>
              <Icon size={16} strokeWidth={1.6} aria-hidden />
              {key === "WiFi"
                ? "Wi-Fi"
                : key === AmenityEnum.PetsAllowed
                  ? "Pet Friendly"
                  : formatEnumString(key)}
            </li>
          ))}
          {!property.isPetsAllowed && (
            <li className={styles.tile}>
              <PawPrint size={16} strokeWidth={1.6} aria-hidden /> Pets not
              allowed
            </li>
          )}
        </ul>
      </section>
    </>
  );
}
