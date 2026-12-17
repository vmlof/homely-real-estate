import { z } from "zod";

const count = z.int().nonnegative();
export const propertyIdSchema = z.int().positive().max(2_147_483_647);

export const portfolioOverviewSchema = z.object({
  summary: z.object({
    totalProperties: count,
    occupiedProperties: count,
    vacantProperties: count,
    occupancyRatePercentage: z.number(),
    monthlyRecurringRevenue: z.number(),
    potentialMonthlyRevenue: z.number(),
    averagePortfolioRating: z.number().nullable(),
    totalReviews: count,
  }),
  applicationFunnel: z.object({
    pendingCount: count,
    approvedCount: count,
    deniedCount: count,
    totalCount: count,
    approvalRatePercentage: z.number(),
  }),
  expiringLeases: z.array(
    z.object({
      leaseId: z.int().positive(),
      propertyId: propertyIdSchema,
      propertyName: z.string(),
      tenantName: z.string(),
      monthlyRent: z.number(),
      endDate: z.iso.date(),
      daysRemaining: z.int(),
    }),
  ),
  marketBenchmarks: z.array(
    z.object({
      city: z.string(),
      beds: count,
      managerAverageRent: z.number(),
      marketAverageRent: z.number().nullable(),
      differencePercentage: z.number().nullable(),
      propertiesCount: count,
    }),
  ),
});

export const listingHealthSchema = z.array(
  z.object({
    propertyId: propertyIdSchema,
    propertyName: z.string(),
    city: z.string(),
    beds: count,
    pricePerMonth: z.number(),
    pendingApplicationsCount: count,
    favoritesCount: count,
    reviewsCount: count,
    score: count.max(100),
    status: z.enum(["Healthy", "NeedsAttention", "Critical"]),
    pricePositioning: z.enum([
      "BelowMarket",
      "Competitive",
      "AboveMarket",
      "NoMarketData",
    ]),
    marketAverageRent: z.number().nullable(),
    priceDifferencePercentage: z.number().nullable(),
    recommendations: z.array(z.string()),
  }),
);

export const updatePriceSchema = z.object({
  pricePerMonth: z.number().positive().multipleOf(0.01),
});

export type PortfolioOverviewResponse = z.infer<typeof portfolioOverviewSchema>;
export type ListingHealthItem = z.infer<typeof listingHealthSchema>[number];
export type UpdatePropertyPricePayload = z.infer<typeof updatePriceSchema>;
