import { useEffect, useRef } from "react";
import mapboxgl from "mapbox-gl";
import "mapbox-gl/dist/mapbox-gl.css";
import type { Property } from "@/types";
import styles from "@/app/(nondashboard)/search/search-page.module.css";

const accessToken = process.env.NEXT_PUBLIC_MAPBOX_ACCESS_TOKEN;
const mapStyle = process.env.NEXT_PUBLIC_MAPBOX_MAP_STYLE;
const rent = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
  maximumFractionDigits: 0,
});

interface MapProps {
  properties?: Property[];
  coordinates: [number, number];
  activeId: number | null;
  onSelect: (id: number) => void;
}

export default function PropertyMap({
  properties,
  coordinates,
  activeId,
  onSelect,
}: MapProps) {
  const containerRef = useRef<HTMLDivElement>(null);
  const mapRef = useRef<mapboxgl.Map | null>(null);
  const markersRef = useRef(new Map<number, mapboxgl.Marker>());
  const [longitude, latitude] = coordinates;

  useEffect(() => {
    const container = containerRef.current;
    if (!container || !accessToken || !mapStyle) return;

    let map: mapboxgl.Map;
    try {
      map = new mapboxgl.Map({
        container,
        accessToken,
        style: mapStyle,
        zoom: 9,
        language: "en",
      });
    } catch {
      const status = document.createElement("p");
      status.className = styles.status;
      status.textContent = "Map unavailable.";
      container.replaceChildren(status);
      return () => status.remove();
    }
    mapRef.current = map;
    map.addControl(
      new mapboxgl.NavigationControl({ showCompass: false }),
      "bottom-right",
    );

    const observer = new ResizeObserver(() => map.resize());
    observer.observe(container);

    return () => {
      observer.disconnect();
      mapRef.current = null;
      map.remove();
    };
  }, []);

  useEffect(() => {
    mapRef.current?.jumpTo({ center: [longitude, latitude], zoom: 9 });
  }, [longitude, latitude]);

  useEffect(() => {
    const map = mapRef.current;
    if (!map || !properties) return;

    const markers = markersRef.current;
    for (const property of properties) {
      const price = rent.format(property.pricePerMonth);
      const button = document.createElement("div");
      button.className = styles.marker;
      button.textContent = price;
      button.setAttribute("aria-label", `${property.name}, ${price} per month`);

      const preview = document.createElement("div");
      preview.className = styles.mapPreview;
      const link = document.createElement("a");
      link.href = `/search/${property.id}`;
      link.textContent = property.name;
      const detail = document.createElement("p");
      detail.textContent = `${price} /mo · ${property.location.address}`;
      preview.append(link, detail);

      const popup = new mapboxgl.Popup({ offset: 22 }).setDOMContent(preview);
      popup.on("open", () => onSelect(property.id));
      const marker = new mapboxgl.Marker({ element: button })
        .setLngLat([
          property.location.coordinates.longitude,
          property.location.coordinates.latitude,
        ])
        .setPopup(popup)
        .addTo(map);
      markers.set(property.id, marker);
    }

    return () => {
      for (const marker of markers.values()) marker.remove();
      markers.clear();
    };
  }, [onSelect, properties]);

  useEffect(() => {
    for (const [id, marker] of markersRef.current) {
      marker.getElement().dataset.active = String(id === activeId);
    }
  }, [activeId, properties]);

  if (!accessToken || !mapStyle) {
    return <p className={styles.status}>Map unavailable.</p>;
  }

  return <div className={styles.mapCanvas} ref={containerRef} />;
}
