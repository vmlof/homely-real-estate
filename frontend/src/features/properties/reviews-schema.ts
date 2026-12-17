import { z } from "zod";

const ratingSchema = z.number().int().min(1).max(5);
const monthSchema = z.string().regex(/^\d{4}-(0[1-9]|1[0-2])$/);

export const propertyReviewsSchema = z.object({
  summary: z.object({
    totalCount: z.number().int().nonnegative(),
    averageRating: z.number().min(1).max(5).nullable(),
    distribution: z.array(
      z.object({
        rating: ratingSchema,
        count: z.number().int().nonnegative(),
      }),
    ),
  }),
  reviews: z.array(
    z.object({
      id: z.number(),
      authorDisplayName: z.string().min(1),
      rating: ratingSchema,
      title: z.string().nullable(),
      message: z.string().nullable(),
      publishedAt: z.iso.datetime({ offset: true }),
      leaseStartMonth: monthSchema,
      leaseEndMonth: monthSchema,
    }),
  ),
});

export type PropertyReviews = z.output<typeof propertyReviewsSchema>;
