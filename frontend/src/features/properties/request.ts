import type { AmenityEnum, HighlightEnum, PropertyTypeEnum } from "@/lib/constants";
import type { CreatePropertyFormData } from "./schema";

const propertyTypeCodes = {
  Rooms: 1,
  Tinyhouse: 2,
  Apartment: 3,
  Villa: 4,
  Townhouse: 5,
  Cottage: 6,
} satisfies Record<PropertyTypeEnum, number>;

const amenityCodes = {
  WasherDryer: 0,
  AirConditioning: 1,
  Dishwasher: 2,
  HighSpeedInternet: 3,
  HardwoodFloors: 4,
  WalkInClosets: 5,
  Microwave: 6,
  Refrigerator: 7,
  Pool: 8,
  Gym: 9,
  Parking: 10,
  PetsAllowed: 11,
  WiFi: 12,
  SmartLock: 13,
  PrivateCourtyard: 14,
  CoveredParking: 15,
  InUnitLaundry: 16,
  CentralAirConditioning: 17,
  FiberInternet: 18,
} satisfies Record<AmenityEnum, number>;

const highlightCodes = {
  HighSpeedInternetAccess: 0,
  WasherDryer: 1,
  AirConditioning: 2,
  Heating: 3,
  SmokeFree: 4,
  CableReady: 5,
  SatelliteTv: 6,
  DoubleVanities: 7,
  TubShower: 8,
  Intercom: 9,
  SprinklerSystem: 10,
  RecentlyRenovated: 11,
  CloseToTransit: 12,
  GreatView: 13,
  QuietNeighborhood: 14,
} satisfies Record<HighlightEnum, number>;

function toCreatePropertyRequest(
  { propertyType, amenities, highlights, ...fields }: CreatePropertyFormData,
  { latitude, longitude }: { latitude: number; longitude: number },
) {
  return {
    ...fields,
    propertyType: propertyTypeCodes[propertyType],
    amenities: amenities.map((amenity) => amenityCodes[amenity]),
    highlights: highlights.map((highlight) => highlightCodes[highlight]),
    latitude,
    longitude,
  };
}

export function toCreatePropertyFormData(
  form: CreatePropertyFormData,
  coordinates: { latitude: number; longitude: number },
  photos: File[],
): FormData {
  const body = new FormData();

  for (const [key, value] of Object.entries(toCreatePropertyRequest(form, coordinates))) {
    if (value == null) continue;

    for (const item of Array.isArray(value) ? value : [value]) {
      body.append(key, String(item));
    }
  }

  for (const photo of photos) {
    body.append("Photos", photo);
  }

  return body;
}
