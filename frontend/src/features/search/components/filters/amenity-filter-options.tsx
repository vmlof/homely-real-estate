import { AmenityEnum, AmenityIcons } from "@/lib/constants";
import { formatEnumString } from "@/lib/utils";
import styles from "@/app/(nondashboard)/search/search-page.module.css";

interface FilterOptionsProps {
  selectedAmenities: readonly string[];
  onAmenityChange: (amenity: AmenityEnum) => void;
}

export default function AmenityFilterOptions({
  selectedAmenities,
  onAmenityChange,
}: FilterOptionsProps) {
  return (
    <fieldset>
      <legend>Amenities</legend>
      <div className={styles.amenities}>
        {Object.values(AmenityEnum).map((amenity) => {
          const Icon = AmenityIcons[amenity];
          return (
            <button
              type="button"
              key={amenity}
              className={styles.control}
              aria-pressed={selectedAmenities.includes(amenity)}
              onClick={() => onAmenityChange(amenity)}
            >
              <Icon size={14} aria-hidden="true" />
              {amenity === AmenityEnum.WiFi
                ? "Wi-Fi"
                : formatEnumString(amenity)}
            </button>
          );
        })}
      </div>
    </fieldset>
  );
}
