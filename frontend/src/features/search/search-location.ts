interface Feature {
  center: [number, number];
}

interface GeoData {
  features?: Feature[] | null;
}

export async function findSearchCoordinates(
  location: string,
): Promise<[number, number] | null> {
  const response = await fetch(
    `https://api.mapbox.com/geocoding/v5/mapbox.places/${encodeURIComponent(
      location,
    )}.json?access_token=${process.env.NEXT_PUBLIC_MAPBOX_ACCESS_TOKEN}&fuzzyMatch=true`,
  );

  const data: GeoData = await response.json();
  if (!(data.features && data.features.length > 0)) return null;

  const [lng, lat] = data.features[0].center;
  return [lng, lat];
}
