import { initialState, setFilters, type FiltersState } from "@/state";
import { useAppDispatch, useAppSelector } from "@/state/redux";
import { usePathname, useRouter } from "next/navigation";
import { useState } from "react";
import { AmenityEnum } from "@/lib/constants";
import AmenityFilterOptions from "./amenity-filter-options";
import FilterRangeSlider from "./filter-range-slider";
import PropertyTypeFilterOptions from "./property-type-filter-options";
import RoomCountSelect from "./room-count-select";
import { buildSearchHref } from "../../search-filter-url";
import styles from "@/app/(nondashboard)/search/search-page.module.css";

interface FiltersFullProps {
  onApply: () => void;
}

export default function FiltersFull({ onApply }: FiltersFullProps) {
  const dispatch = useAppDispatch();
  const router = useRouter();
  const pathname = usePathname();
  const filters = useAppSelector((state) => state.global.filters);
  const [draft, setDraft] = useState<Partial<FiltersState>>({});
  const values = { ...filters, ...draft };

  function apply(nextFilters: FiltersState) {
    dispatch(setFilters(nextFilters));
    router.push(buildSearchHref(pathname, nextFilters), { scroll: false });
    onApply();
  }

  function edit(changes: Partial<FiltersState>) {
    setDraft((current) => ({ ...current, ...changes }));
  }

  function handleAmenityChange(amenity: AmenityEnum) {
    const amenities = values.amenities.includes(amenity)
      ? values.amenities.filter((item) => item !== amenity)
      : [...values.amenities, amenity];
    edit({ amenities });
  }

  return (
    <form
      className={styles.filterForm}
      onSubmit={(event) => {
        event.preventDefault();
        apply(values);
      }}
    >
      <PropertyTypeFilterOptions
        selectedType={values.propertyType}
        onTypeChange={(type) =>
          edit({ propertyType: values.propertyType === type ? "any" : type })
        }
      />
      <FilterRangeSlider
        title="Monthly rent"
        range={values.priceRange}
        max={10000}
        formatValue={(value) => `$${value.toLocaleString("en-US")}`}
        onRangeChange={(priceRange) => edit({ priceRange })}
      />
      <div className={styles.rooms}>
        <div className={styles.field}>
          <span>Bedrooms</span>
          <RoomCountSelect
            room="bed"
            value={values.beds}
            onValueChange={(beds) => edit({ beds: beds ?? "any" })}
            anyLabel="Any beds"
            triggerClassName={styles.select}
          />
        </div>
        <div className={styles.field}>
          <span>Bathrooms</span>
          <RoomCountSelect
            room="bath"
            value={values.baths}
            onValueChange={(baths) => edit({ baths: baths ?? "any" })}
            anyLabel="Any baths"
            triggerClassName={styles.select}
          />
        </div>
      </div>
      <FilterRangeSlider
        title="Floor area"
        range={values.squareFeet}
        max={5000}
        formatValue={(value) => `${value.toLocaleString("en-US")} ft²`}
        onRangeChange={(squareFeet) => edit({ squareFeet })}
      />
      <AmenityFilterOptions
        selectedAmenities={values.amenities}
        onAmenityChange={handleAmenityChange}
      />
      <label className={styles.field}>
        Available from
        <input
          className={styles.control}
          type="date"
          value={values.availableFrom === "any" ? "" : values.availableFrom}
          onChange={(event) =>
            edit({ availableFrom: event.target.value || "any" })
          }
        />
      </label>
      <div className={styles.filterActions}>
        <button className={`${styles.control} ${styles.primary}`} type="submit">
          Apply filters
        </button>
        <button
          className={styles.control}
          type="button"
          onClick={() =>
            setDraft({
              ...initialState.filters,
              location: filters.location,
              coordinates: filters.coordinates,
            })
          }
        >
          Clear all
        </button>
      </div>
    </form>
  );
}
