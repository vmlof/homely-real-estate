import { z } from "zod";

export const alertFrequencies = ["instant", "daily", "weekly"] as const;

export const frequencyLabels = {
  instant: "Instant",
  daily: "Daily",
  weekly: "Weekly",
} as const;

export const propertyAlertCriteria = z.object({
  city: z
    .string()
    .trim()
    .min(1, "Enter a region.")
    .max(100, "Use 100 characters or fewer for the region."),
  maxRent: z
    .number()
    .int("Enter the maximum rent in whole dollars.")
    .min(0, "Maximum rent cannot be negative.")
    .max(2_147_483_647, "Enter a lower maximum rent.")
    .nullable(),
  minimumBedrooms: z.number().int().min(0).max(3),
  petsAllowed: z.boolean(),
  parkingIncluded: z.boolean(),
  frequency: z.enum(alertFrequencies, "Choose an alert frequency."),
});

export type AlertCriteria = z.output<typeof propertyAlertCriteria>;
