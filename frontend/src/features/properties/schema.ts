import { z } from "zod";
import { AmenityEnum, HighlightEnum } from "@/lib/constants";
import { propertySchema } from "@/lib/schemas";

const offeredRentSchema = z
  .union([
    z.literal("").transform(() => undefined),
    z.string().trim().regex(/^\d+(?:\.\d{1,2})?$/, "Enter a rent with up to two decimal places.")
      .transform(Number)
      .pipe(z.number().positive().max(Number.MAX_SAFE_INTEGER / 100)),
  ])
  .optional();

export const createPropertyFormSchema = propertySchema
  .omit({ photoUrls: true })
  .extend({
    sixMonthRent: offeredRentSchema,
    twelveMonthRent: offeredRentSchema,
    amenities: z
      .array(z.enum(AmenityEnum))
      .min(1, "Select at least one amenity"),
    highlights: z
      .array(z.enum(HighlightEnum))
      .min(1, "Select at least one highlight"),
  });

export type CreatePropertyFormData = z.output<typeof createPropertyFormSchema>;
