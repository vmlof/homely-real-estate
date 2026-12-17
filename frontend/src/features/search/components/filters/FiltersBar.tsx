import { Popover } from "@base-ui/react/popover";
import { ChevronDown, Search, SlidersHorizontal, X } from "lucide-react";
import { usePathname, useRouter } from "next/navigation";
import React, { useState, type ReactNode } from "react";
import { initialState, setFilters, type FiltersState } from "@/state";
import { useAppDispatch, useAppSelector, useAppStore } from "@/state/redux";
import { buildSearchHref } from "../../search-filter-url";
import { findSearchCoordinates } from "../../search-location";
import { Dialog } from "@base-ui/react/dialog";
import { DialogContent, DialogTitle } from "@/components/ui/dialog";
import { formatEnumString } from "@/lib/utils";
import FiltersFull from "./FiltersFull";
import PropertyTypeFilterOptions from "./property-type-filter-options";
import PriceRangeSelects from "./price-range-selects";
import RoomCountSelect from "./room-count-select";
import styles from "@/app/(nondashboard)/search/search-page.module.css";

interface QuickFilterProps {
  label: string;
  active: boolean;
  children: ReactNode;
}

function QuickFilter({ label, active, children }: QuickFilterProps) {
  return (
    <Popover.Root>
      <Popover.Trigger className={styles.control} data-active={active}>
        {label}
        <ChevronDown size={14} aria-hidden="true" />
      </Popover.Trigger>
      <Popover.Portal>
        <Popover.Positioner
          align="start"
          sideOffset={6}
          className={styles.filterPositioner}
        >
          <Popover.Popup className={styles.quickFilter} aria-label={label}>
            {children}
          </Popover.Popup>
        </Popover.Positioner>
      </Popover.Portal>
    </Popover.Root>
  );
}

interface FiltersBarProps {
  children: ReactNode;
}

export default function FiltersBar({ children }: FiltersBarProps) {
  const dispatch = useAppDispatch();
  const store = useAppStore();
  const router = useRouter();
  const pathname = usePathname();
  const filters = useAppSelector((state) => state.global.filters);
  const [filtersOpen, setFiltersOpen] = useState(false);
  const [locationDraft, setLocationDraft] = useState<string | null>(null);
  const [isSearching, setIsSearching] = useState(false);
  const [locationError, setLocationError] = useState("");
  const searchInput = locationDraft ?? filters.location;
  const hasPrice = filters.priceRange.some((value) => value !== null);
  const hasRooms = filters.beds !== "any" || filters.baths !== "any";
  const hasAvailability = filters.availableFrom !== "any";
  const defaults = initialState.filters;

  interface Chips {
    key: string;
    label: string;
    clear: Partial<FiltersState>;
  }

  const chips: Chips[] = [];

  if (filters.propertyType !== "any")
    chips.push({
      key: "type",
      label:
        filters.propertyType === "Tinyhouse"
          ? "Tiny house"
          : filters.propertyType,
      clear: { propertyType: defaults.propertyType },
    });
  if (hasPrice) {
    const [min, max] = filters.priceRange;
    const label =
      min !== null && max !== null
        ? `$${min}–$${max}/mo`
        : min !== null
          ? `From $${min}/mo`
          : `Up to $${max}/mo`;
    chips.push({
      key: "price",
      label,
      clear: { priceRange: defaults.priceRange },
    });
  }
  if (filters.beds !== "any")
    chips.push({
      key: "beds",
      label: `Beds: ${filters.beds}`,
      clear: { beds: defaults.beds },
    });
  if (filters.baths !== "any")
    chips.push({
      key: "baths",
      label: `Baths: ${filters.baths}`,
      clear: { baths: defaults.baths },
    });
  if (hasAvailability)
    chips.push({
      key: "date",
      label: `Available from ${filters.availableFrom}`,
      clear: { availableFrom: defaults.availableFrom },
    });
  const [areaMin, areaMax] = filters.squareFeet;
  if (areaMin !== null || areaMax !== null) {
    const label =
      areaMin !== null && areaMax !== null
        ? `${areaMin}–${areaMax} ft²`
        : areaMin !== null
          ? `From ${areaMin} ft²`
          : `Up to ${areaMax} ft²`;
    chips.push({
      key: "area",
      label,
      clear: { squareFeet: defaults.squareFeet },
    });
  }
  for (const amenity of filters.amenities)
    chips.push({
      key: `amenity-${amenity}`,
      label: amenity === "WiFi" ? "Wi-Fi" : formatEnumString(amenity),
      clear: {
        amenities: filters.amenities.filter((value) => value !== amenity),
      },
    });

  function updateFilters(changes: Partial<FiltersState>) {
    const nextFilters = { ...store.getState().global.filters, ...changes };
    dispatch(setFilters(nextFilters));
    router.push(buildSearchHref(pathname, nextFilters), { scroll: false });
  }

  async function handleLocationSearch(
    event: React.SubmitEvent<HTMLFormElement>,
  ) {
    event.preventDefault();
    const location = searchInput.trim();
    if (!location || isSearching) return;

    setLocationError("");
    setIsSearching(true);
    try {
      const coordinates = await findSearchCoordinates(location);
      if (!coordinates) {
        setLocationError(
          "Location not found. Try a city, neighborhood, or address.",
        );
        return;
      }
      setLocationDraft(null);
      updateFilters({ location, coordinates });
    } catch {
      setLocationError("Unable to search for this location. Please try again.");
    } finally {
      setIsSearching(false);
    }
  }

  return (
    <>
      <div className={styles.toolbar}>
        <form
          className={styles.location}
          role="search"
          onSubmit={handleLocationSearch}
        >
          <label className="sr-only" htmlFor="search-location">
            Location
          </label>
          <input
            id="search-location"
            type="search"
            value={searchInput}
            placeholder="City, neighborhood, or address"
            onChange={(event) => {
              setLocationDraft(event.target.value);
              setLocationError("");
            }}
            aria-describedby={
              locationError ? "search-location-error" : undefined
            }
            disabled={isSearching}
            required
          />
          <button
            type="submit"
            aria-label="Search location"
            disabled={isSearching}
          >
            <Search size={17} aria-hidden="true" />
          </button>
        </form>
        <Dialog.Root open={filtersOpen} onOpenChange={setFiltersOpen}>
          <Dialog.Trigger
            className={styles.control}
            data-active={chips.length > 0}
          >
            <SlidersHorizontal size={15} aria-hidden="true" />
            Filters{chips.length > 0 && <span>· {chips.length}</span>}
          </Dialog.Trigger>
          <DialogContent className={styles.filterDialog}>
            <DialogTitle>Filters</DialogTitle>
            {filtersOpen && (
              <FiltersFull onApply={() => setFiltersOpen(false)} />
            )}
          </DialogContent>
        </Dialog.Root>
        <QuickFilter
          label="Property type"
          active={filters.propertyType !== "any"}
        >
          <PropertyTypeFilterOptions
            selectedType={filters.propertyType}
            onTypeChange={(type) =>
              updateFilters({
                propertyType:
                  filters.propertyType === type ? defaults.propertyType : type,
              })
            }
          />
        </QuickFilter>
        <QuickFilter label="Price" active={hasPrice}>
          <PriceRangeSelects
            range={filters.priceRange}
            onPriceChange={(value, isMin) => {
              const range: FiltersState["priceRange"] = [...filters.priceRange];
              range[isMin ? 0 : 1] =
                value && value !== "any" ? Number(value) : null;
              updateFilters({ priceRange: range });
            }}
          />
        </QuickFilter>
        <QuickFilter label="Rooms" active={hasRooms}>
          <div className={styles.rooms}>
            <RoomCountSelect
              room="bed"
              value={filters.beds}
              onValueChange={(beds) => updateFilters({ beds: beds ?? "any" })}
              anyLabel="Any beds"
              triggerClassName={styles.select}
            />
            <RoomCountSelect
              room="bath"
              value={filters.baths}
              onValueChange={(baths) =>
                updateFilters({ baths: baths ?? "any" })
              }
              anyLabel="Any baths"
              triggerClassName={styles.select}
            />
          </div>
        </QuickFilter>
        <QuickFilter label="Availability" active={hasAvailability}>
          <label className={styles.field}>
            Available from
            <input
              className={styles.control}
              type="date"
              value={hasAvailability ? filters.availableFrom : ""}
              onChange={(event) =>
                updateFilters({ availableFrom: event.target.value || "any" })
              }
            />
          </label>
        </QuickFilter>
        {children}
      </div>
      {chips.length > 0 && (
        <ul className={styles.chips} aria-label="Active filters">
          {chips.map(({ key, label, clear }) => (
            <li key={key}>
              <button
                type="button"
                className={styles.chip}
                aria-label={`Remove filter: ${label}`}
                onClick={() => updateFilters(clear)}
              >
                {label}
                <X size={13} aria-hidden="true" />
              </button>
            </li>
          ))}
        </ul>
      )}
      {locationError && (
        <p id="search-location-error" role="alert" className={styles.alert}>
          {locationError}
        </p>
      )}
    </>
  );
}
