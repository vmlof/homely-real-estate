import { z } from "zod";

export const reviewMessageMin = 30;
export const reviewMessageMax = 255;
export const reviewTitleMax = 150;

export const residenceReviewSchema = z.object({
  title: z
    .string()
    .trim()
    .max(reviewTitleMax, "Keep your title within 150 characters.")
    .nullable(),
  rating: z.number().int().min(1).max(5),
  message: z
    .string()
    .trim()
    .min(reviewMessageMin, "Write at least 30 characters for your review.")
    .max(reviewMessageMax, "Keep your review within 255 characters."),
});
