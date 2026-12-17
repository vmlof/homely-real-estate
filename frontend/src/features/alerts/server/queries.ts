import "server-only";
import { z } from "zod";
import { fetchWithAuth } from "@/lib/auth/fetch";
import { alertFrequencies } from "../alert-preferences";

const savedAlertSchema = z.object({
  id: z.number(),
  city: z.string(),
  maxMonthlyRent: z.number(),
  minimumBedRooms: z.number(),
  isPetAllowed: z.boolean(),
  isParkingIncluded: z.boolean(),
  isActive: z.boolean(),
  frequency: z
    .union([z.literal(0), z.literal(1), z.literal(2)])
    .transform((frequency) => alertFrequencies[frequency]),
});

export type SavedAlert = z.output<typeof savedAlertSchema>;

export async function getTenantAlerts(): Promise<SavedAlert[] | null> {
  try {
    return savedAlertSchema.array().parse(await fetchWithAuth("/alerts"));
  } catch {
    return null;
  }
}
