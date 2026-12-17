import { PropertyTypeEnum, PropertyTypeIcons } from "@/lib/constants";
import styles from "@/app/(nondashboard)/search/search-page.module.css";

interface FilterOptionsProps {
  selectedType: string;
  onTypeChange: (type: PropertyTypeEnum) => void;
}

export default function PropertyTypeFilterOptions({
  selectedType,
  onTypeChange,
}: FilterOptionsProps) {
  return (
    <fieldset>
      <legend>Property type</legend>
      <div className={styles.typeGrid}>
        {Object.values(PropertyTypeEnum).map((type) => {
          const Icon = PropertyTypeIcons[type];
          return (
            <button
              type="button"
              key={type}
              className={styles.control}
              aria-pressed={selectedType === type}
              onClick={() => onTypeChange(type)}
            >
              <Icon size={18} aria-hidden="true" />
              {type === PropertyTypeEnum.Tinyhouse ? "Tiny house" : type}
            </button>
          );
        })}
      </div>
    </fieldset>
  );
}
