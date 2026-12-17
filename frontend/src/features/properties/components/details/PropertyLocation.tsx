"use client";

import { useEffect, useRef, useState } from "react";
import type { Map as PropertyMap } from "mapbox-gl";
import "mapbox-gl/dist/mapbox-gl.css";
import { LocateFixed, MapPin } from "lucide-react";
import type { Property } from "@/types";
import styles from "./listing.module.css";

const accessToken = process.env.NEXT_PUBLIC_MAPBOX_ACCESS_TOKEN;
const mapStyle =
  process.env.NEXT_PUBLIC_MAPBOX_MAP_STYLE?.trim() ||
  "mapbox://styles/mapbox/light-v11";

interface PropertyLocationProps {
  location: Property["location"];
  propertyName: string;
}

export default function PropertyLocation({
  location,
  propertyName,
}: PropertyLocationProps) {
  const containerRef = useRef<HTMLDivElement>(null);
  const mapRef = useRef<PropertyMap>(null);
  const [mapStatus, setMapStatus] = useState<"loading" | "ready" | "failed">(
    "loading",
  );
  const { latitude, longitude } = location?.coordinates ?? {};
  const coordinatesAvailable =
    typeof latitude === "number" &&
    Math.abs(latitude) <= 90 &&
    typeof longitude === "number" &&
    Math.abs(longitude) <= 180;
  const address = [
    location?.address,
    location?.city,
    location?.state,
    location?.postalCode,
    location?.country,
  ]
    .filter(Boolean)
    .join(", ");
  const destination =
    address || (coordinatesAvailable ? `${latitude},${longitude}` : "");

  useEffect(() => {
    const container = containerRef.current;
    if (!container || !accessToken || !coordinatesAvailable) return;

    let map: PropertyMap | undefined;
    let resizeObserver: ResizeObserver | undefined;
    let cancelled = false;
    void import("mapbox-gl")
      .then(({ default: mapboxgl }) => {
        if (cancelled) return;
        setMapStatus("loading");
        const propertyMap = new mapboxgl.Map({
          container,
          accessToken,
          style: mapStyle,
          center: [longitude, latitude],
          zoom: 14,
        });
        map = propertyMap;
        mapRef.current = propertyMap;

        let loaded = false;
        propertyMap.once("load", () => {
          loaded = true;
          if (!cancelled) setMapStatus("ready");
        });
        propertyMap.on("error", (event) => {
          if (!cancelled && !loaded && !("sourceId" in event)) {
            setMapStatus("failed");
          }
        });

        resizeObserver = new ResizeObserver(() => propertyMap.resize());
        resizeObserver.observe(container);

        const marker = document.createElement("a");
        marker.className = styles.mapMarker;
        marker.textContent = propertyName;
        marker.href = `https://maps.google.com/?q=${encodeURIComponent(destination)}`;
        marker.target = "_blank";
        marker.rel = "noopener noreferrer";
        marker.setAttribute("aria-label", `Get directions to ${propertyName}`);
        new mapboxgl.Marker({
          element: marker,
          anchor: "bottom",
          offset: [0, -5],
        })
          .setLngLat([longitude, latitude])
          .addTo(propertyMap);
      })
      .catch(() => {
        if (!cancelled) setMapStatus("failed");
      });

    return () => {
      cancelled = true;
      resizeObserver?.disconnect();
      mapRef.current = null;
      map?.remove();
    };
  }, [coordinatesAvailable, destination, latitude, longitude, propertyName]);

  const canLoadMap = coordinatesAvailable && !!accessToken;
  const showControls = canLoadMap && mapStatus === "ready";

  return (
    <section className={styles.locationSection} aria-labelledby="location">
      <header className={styles.mapHead}>
        <div>
          <h2 id="location">Neighborhood &amp; location</h2>
          <p>{address || "Address unavailable"}</p>
        </div>
      </header>
      <div className={styles.mapPreview}>
        {canLoadMap && (
          <div
            className={styles.map}
            ref={containerRef}
            aria-label="Property map"
          />
        )}
        {showControls ? (
          <div className={styles.mapControls}>
            <button
              type="button"
              aria-label="Zoom in"
              onClick={() => mapRef.current?.zoomIn()}
            >
              +
            </button>
            <button
              type="button"
              aria-label="Zoom out"
              onClick={() => mapRef.current?.zoomOut()}
            >
              −
            </button>
            <button
              type="button"
              aria-label="Recenter map"
              onClick={() => {
                if (longitude != null && latitude != null)
                  mapRef.current?.flyTo({
                    center: [longitude, latitude],
                    zoom: 14,
                  });
              }}
            >
              <LocateFixed size={15} aria-hidden />
            </button>
          </div>
        ) : canLoadMap && mapStatus === "loading" ? (
          <p className={styles.mapFallback} role="status">
            Loading map…
          </p>
        ) : (
          <div className={styles.mapFallback}>
            <MapPin size={22} aria-hidden />
            <p>Interactive map unavailable</p>
            {destination && (
              <a
                className={styles.textLink}
                href={`https://maps.google.com/?q=${encodeURIComponent(destination)}`}
                target="_blank"
                rel="noopener noreferrer"
              >
                Get directions
              </a>
            )}
          </div>
        )}
      </div>
    </section>
  );
}
