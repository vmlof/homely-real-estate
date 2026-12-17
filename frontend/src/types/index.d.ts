import type { AmenityEnum, HighlightEnum } from "@/lib/constants";

export interface Property {
  id: number;
  name: string;
  description: string;
  pricePerMonth: number;
  sixMonthRent?: number | null;
  twelveMonthRent?: number | null;
  securityDeposit: number;
  applicationFee: number;
  photoUrls: string[];
  amenities: AmenityEnum[];
  highLights: HighlightEnum[];
  isPetsAllowed: boolean;
  isParkingIncluded: boolean;
  beds: number;
  baths: number;
  squareFeet: number;
  propertyType: number;
  postedDate: string;
  averageRating: number | null;
  numberOfReviews: number | null;
  location: {
    address: string;
    city: string;
    state: string;
    country: string;
    postalCode: string;
    coordinates: {
      latitude: number;
      longitude: number;
    };
  };
}

export interface FavoriteProperty extends Property {
  availableFrom?: string | null;
  reviewsCount?: number;
}

export interface Lease {
  id: number;
  startDate: string;
  endDate: string;
  rent: number;
  deposit: number;
  propertyId: number;
  tenant: Tenant;
}

interface Tenant {
  name: string;
  phoneNumber: string;
  email: "email@example.com";
}

declare global {
  enum AmenityEnum {
    WasherDryer = "WasherDryer",
    AirConditioning = "AirConditioning",
    Dishwasher = "Dishwasher",
    HighSpeedInternet = "HighSpeedInternet",
    HardwoodFloors = "HardwoodFloors",
    WalkInClosets = "WalkInClosets",
    Microwave = "Microwave",
    Refrigerator = "Refrigerator",
    Pool = "Pool",
    Gym = "Gym",
    Parking = "Parking",
    PetsAllowed = "PetsAllowed",
    WiFi = "WiFi",
  }

  enum HighlightEnum {
    HighSpeedInternetAccess = "HighSpeedInternetAccess",
    WasherDryer = "WasherDryer",
    AirConditioning = "AirConditioning",
    Heating = "Heating",
    SmokeFree = "SmokeFree",
    CableReady = "CableReady",
    SatelliteTv = "SatelliteTv",
    DoubleVanities = "DoubleVanities",
    TubShower = "TubShower",
    Intercom = "Intercom",
    SprinklerSystem = "SprinklerSystem",
    RecentlyRenovated = "RecentlyRenovated",
    CloseToTransit = "CloseToTransit",
    GreatView = "GreatView",
    QuietNeighborhood = "QuietNeighborhood",
  }

  enum PropertyTypeEnum {
    Rooms = "Rooms",
    Tinyhouse = "Tinyhouse",
    Apartment = "Apartment",
    Villa = "Villa",
    Townhouse = "Townhouse",
    Cottage = "Cottage",
  }

  interface CardProps {
    property: Pick<
      Property,
      | "id"
      | "name"
      | "photoUrls"
      | "beds"
      | "baths"
      | "squareFeet"
      | "pricePerMonth"
      | "averageRating"
      | "numberOfReviews"
      | "isParkingIncluded"
      | "isPetsAllowed"
    > & { location: Pick<Property["location"], "address" | "city"> };
    isFavorite: boolean;
    onFavoriteToggle?: () => void;
    favoriteDisabled?: boolean;
    showFavoriteButton?: boolean;
    propertyLink?: string;
  }

  interface CardCompactProps {
    property: Property;
    isFavorite: boolean;
    onFavoriteToggle: () => void;
    favoriteDisabled?: boolean;
    showFavoriteButton?: boolean;
    propertyLink?: string;
  }

  interface HeaderProps {
    title: string;
    subtitle: string;
  }
}
