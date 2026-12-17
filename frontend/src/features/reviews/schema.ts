import { z } from "zod";
import { residenceSchema } from "@/features/residences/schema";

export const ownReviewSchema = z.object({
  propertyAddress: z.string(),
  propertyCity: z.string(),
  title: z.string().nullable(),
  message: z.string().nullable(),
  rating: z.number().int().min(1).max(5),
  createdOn: z.iso.datetime({ offset: true }),
  userName: z.string(),
  canEdit: z.boolean(),
});

export type OwnReview = z.output<typeof ownReviewSchema>;

export const tenantReviewListItemSchema = z.object({
  review: ownReviewSchema,
  property: residenceSchema.shape.property.pick({
    id: true,
    name: true,
    photoUrls: true,
  }),
  leaseStart: z.iso.date().nullable(),
  leaseEnd: z.iso.date().nullable(),
});

export type TenantReview = OwnReview &
  Omit<z.output<typeof tenantReviewListItemSchema>, "review">;
