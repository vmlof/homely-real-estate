import { z } from "zod";

export const residenceSchema = z.object({
  leaseId: z.number(),
  startDate: z.iso.date(),
  endDate: z.iso.date(),
  status: z.enum(["Upcoming", "Active", "Ended"]),
  canWriteReview: z.boolean(),
  monthlyRent: z.number(),
  property: z.object({
    id: z.number(),
    name: z.string(),
    photoUrls: z.array(z.string()),
    location: z.object({
      address: z.string(),
      city: z.string(),
      country: z.string(),
    }),
    isPetsAllowed: z.boolean(),
    isParkingIncluded: z.boolean(),
    beds: z.number(),
    baths: z.number(),
    squareFeet: z.number(),
    pricePerMonth: z.number(),
    averageRating: z.number().nullable(),
    numberOfReviews: z.number().nullable(),
  }),
});

export const residenceDetailSchema = z.object({
  residence: residenceSchema,
});

export type Residence = z.output<typeof residenceSchema>;
