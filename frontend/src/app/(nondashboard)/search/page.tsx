"use client";

import { useCallback, useEffect, useRef, useState } from "react";
import { useSearchParams } from "next/navigation";
import { List, Map as MapIcon, Maximize, Minimize } from "lucide-react";
import { initialState, setFilters } from "@/state";
import { useAppDispatch, useAppSelector } from "@/state/redux";
import FiltersBar from "@/features/search/components/filters/FiltersBar";
import Map from "@/features/search/components/Map";
import Listings, { sorters } from "@/features/search/components/Listings";
import SearchViewMode, {
  type SearchLayoutMode,
} from "@/features/search/components/search-view-mode";
import { parseSearchFilters } from "@/features/search/search-filter-url";
import { useProperties } from "@/features/properties/queries";
import styles from "./search-page.module.css";

export default function SearchPage() {
  const searchParams = useSearchParams();
  const dispatch = useAppDispatch();
  const filters = useAppSelector((state) => state.global.filters);
  const { data, isLoading, isError } = useProperties(filters);
  const [layout, setLayout] = useState<SearchLayoutMode>("grid-map");
  const [sort, setSort] = useState<keyof typeof sorters>("recommended");
  const [mobileMap, setMobileMap] = useState(false);
  const [expandedMap, setExpandedMap] = useState(false);
  const [selectedId, setSelectedId] = useState<number | null>(null);
  const [highlightedId, setHighlightedId] = useState<number | null>(null);
  const resultsRef = useRef<HTMLElement>(null);
  const compare = sorters[sort];
  const properties =
    compare && data ? [...data.properties].sort(compare) : data?.properties;

  useEffect(() => {
    dispatch(
      setFilters({
        ...initialState.filters,
        ...parseSearchFilters(searchParams),
      }),
    );
  }, [dispatch, searchParams]);

  const selectProperty = useCallback((id: number) => {
    setSelectedId(id);
    if (resultsRef.current?.checkVisibility({ visibilityProperty: true })) {
      resultsRef.current
        ?.querySelector(`[data-property-id="${id}"]`)
        ?.scrollIntoView({ block: "nearest" });
    }
  }, []);

  return (
    <main className={styles.page} data-search-page data-mobile-map={mobileMap}>
      <a className={styles.skip} href="#search-results">
        Skip to results
      </a>
      <div className={styles.stickyToolbar}>
        <FiltersBar>
          <div className={styles.resultControls}>
            <span className={styles.count} role="status">
              {data &&
                !isError &&
                `${data.properties.length} ${data.properties.length === 1 ? "property" : "properties"}`}
            </span>
            <select
              aria-label="Sort properties"
              className={styles.control}
              value={sort}
              onChange={(event) =>
                setSort(event.target.value as keyof typeof sorters)
              }
            >
              <option value="recommended">Recommended</option>
              <option value="priceAsc">Lowest price</option>
              <option value="priceDesc">Highest price</option>
              <option value="newest">Newest</option>
              <option value="rating">Highest rated</option>
              <option value="area">Largest area</option>
            </select>
            <SearchViewMode
              layout={layout}
              onLayoutChange={(mode) => {
                setLayout(mode);
                setExpandedMap(false);
              }}
            />
          </div>
        </FiltersBar>
      </div>
      <div
        className={styles.workspace}
        data-layout={layout}
        data-expanded-map={expandedMap}
      >
        <section
          className={styles.results}
          id="search-results"
          ref={resultsRef}
          aria-labelledby="results-title"
          tabIndex={-1}
        >
          <h1 id="results-title">Rentals in {filters.location}</h1>
          <Listings
            properties={properties}
            isLoading={isLoading}
            isError={isError}
            viewMode={layout === "list-map" ? "list" : "grid"}
            activeId={highlightedId ?? selectedId}
            onHighlight={setHighlightedId}
          />
        </section>
        <section className={styles.map} aria-label="Property map">
          <Map
            properties={isError ? undefined : data?.properties}
            coordinates={filters.coordinates}
            activeId={highlightedId ?? selectedId}
            onSelect={selectProperty}
          />
          <button
            type="button"
            className={`${styles.control} ${styles.expandMap}`}
            onClick={() => setExpandedMap(!expandedMap)}
          >
            {expandedMap ? (
              <Minimize size={16} aria-hidden="true" />
            ) : (
              <Maximize size={16} aria-hidden="true" />
            )}
            {expandedMap ? "Show results" : "Expand map"}
          </button>
        </section>
      </div>
      <button
        type="button"
        className={`${styles.control} ${styles.primary} ${styles.mobileToggle}`}
        onClick={() => setMobileMap(!mobileMap)}
      >
        {mobileMap ? (
          <List size={17} aria-hidden="true" />
        ) : (
          <MapIcon size={17} aria-hidden="true" />
        )}
        {mobileMap ? "Show results" : "Show map"}
      </button>
    </main>
  );
}
