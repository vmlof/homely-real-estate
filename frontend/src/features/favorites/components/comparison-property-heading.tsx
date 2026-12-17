import { X } from "lucide-react";
import Image from "next/image";
import Link from "next/link";
import { useState } from "react";
import favorites from "@/app/(dashboard)/tenants/favorites/favorites.module.css";
import type { FavoriteProperty } from "@/types";
import { managerHouseImage } from "@/features/manager/presentation";
import styles from "./favorites-comparison.module.css";

interface ComparisonPropertyHeadingProps {
  property: FavoriteProperty;
  today: string;
  isRemoving: boolean;
  onRemove: (id: number) => void;
  onApply: (id: number) => void;
}

export default function ComparisonPropertyHeading({
  property,
  today,
  isRemoving,
  onRemove,
  onApply,
}: ComparisonPropertyHeadingProps) {
  const [failedPhoto, setFailedPhoto] = useState<string>();
  const photo = property.photoUrls?.[0];
  const isRemote = Boolean(photo && /^https?:\/\//i.test(photo));
  const isLocal = photo?.startsWith("/") && !photo.startsWith("//");
  const usablePhoto = photo && photo !== failedPhoto && (isRemote || isLocal);
  const reserved = Boolean(
    property.availableFrom && property.availableFrom > today,
  );

  const address = [
    property.location.address,
    property.location.city,
    property.location.state,
  ]
    .filter(Boolean)
    .join(", ");

  return (
    <th scope="col" className={styles.property}>
      <div className={styles.photo}>
        <Image
          src={usablePhoto ? photo : managerHouseImage}
          alt=""
          fill
          sizes="(max-width: 767px) 200px, 360px"
          unoptimized={Boolean(usablePhoto && isRemote)}
          onError={usablePhoto ? () => setFailedPhoto(photo) : undefined}
        />
        <button
          type="button"
          className={styles.remove}
          aria-label={`Remove ${property.name} from favorites`}
          title="Remove from favorites"
          onClick={() => onRemove(property.id)}
          disabled={isRemoving}
        >
          <X size={14} aria-hidden="true" />
        </button>
      </div>
      <h2 title={property.name}>{property.name}</h2>
      <p className={styles.address} title={address}>
        {address}
      </p>
      <div className={styles.propertyActions}>
        <Link className={favorites.secondary} href={`/search/${property.id}`}>
          View property
        </Link>
        <button
          type="button"
          className={favorites.primary}
          onClick={() => onApply(property.id)}
          disabled={reserved}
          title={
            reserved ? "This property has a lease reservation." : undefined
          }
        >
          Apply now
        </button>
      </div>
    </th>
  );
}
