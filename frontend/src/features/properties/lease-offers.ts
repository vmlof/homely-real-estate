import type { Property } from "@/types";

export interface LeaseOffer {
  months: 6 | 12;
  monthlyRent: number;
}

export function getLeaseOffers(property: Property): LeaseOffer[] {
  const offers: LeaseOffer[] = [];
  if (property.twelveMonthRent != null) {
    offers.push({ months: 12, monthlyRent: property.twelveMonthRent });
  }
  if (property.sixMonthRent != null) {
    offers.push({ months: 6, monthlyRent: property.sixMonthRent });
  }
  return offers;
}
