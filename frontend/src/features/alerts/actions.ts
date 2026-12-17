"use server";

import { revalidatePath } from "next/cache";
import { z } from "zod";

import { authErrorMessage } from "@/lib/api-errors";
import { Role } from "@/lib/auth/auth-types";
import { fetchWithAuth } from "@/lib/auth/fetch";
import { getSession } from "@/lib/session";
import {
  alertFrequencies,
  propertyAlertCriteria,
  type AlertCriteria,
} from "./alert-preferences";

const frequencyValues = {
  instant: 0,
  daily: 1,
  weekly: 2,
} satisfies Record<AlertCriteria["frequency"], number>;

type CreateAlertResult = { ok: true } | { ok: false; error: string };

export async function createAlertAction(
  input: unknown,
  expectedUserId: string,
): Promise<CreateAlertResult> {
  const parsed = propertyAlertCriteria.safeParse(input);
  if (!parsed.success) {
    return { ok: false, error: parsed.error.issues[0].message };
  }

  const criteria = parsed.data;
  if (criteria.maxRent === null || criteria.maxRent <= 0) {
    return {
      ok: false,
      error: "Enter a maximum monthly rent greater than zero.",
    };
  }
  if (criteria.minimumBedrooms < 1) {
    return { ok: false, error: "Choose at least one bedroom." };
  }

  try {
    const session = await getSession();
    if (
      session?.user.role !== Role.Tenant ||
      session.user.id !== expectedUserId
    ) {
      return { ok: false, error: "A matching tenant session is required." };
    }

    const alert = await fetchWithAuth<{ id: number; isActive: boolean }>(
      "/alerts",
      {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          city: criteria.city,
          maxMonthlyRent: criteria.maxRent,
          minimumBedRooms: criteria.minimumBedrooms,
          isPetAllowed: criteria.petsAllowed,
          isParkingIncluded: criteria.parkingIncluded,
          frequency: frequencyValues[criteria.frequency],
          email: session.user.email,
        }),
      },
    );

    if (!alert)
      return { ok: false, error: "Unable to confirm the alert was created." };

    revalidatePath("/tenants/alerts");
    return { ok: true };
  } catch (error) {
    return { ok: false, error: authErrorMessage(error) };
  }
}

const preferencesSchema = z.union([
  z.strictObject({ frequency: z.enum(alertFrequencies) }),
  z.strictObject({ isActive: z.boolean() }),
]);

async function mutateAlert(
  path: string,
  options: RequestInit,
  expectedUserId: string,
): Promise<CreateAlertResult> {
  try {
    const session = await getSession();
    if (
      session?.user.role !== Role.Tenant ||
      session.user.id !== expectedUserId
    ) {
      return { ok: false, error: "A matching tenant session is required." };
    }

    await fetchWithAuth<void>(path, options);
    revalidatePath("/tenants/alerts");
    return { ok: true };
  } catch (error) {
    return { ok: false, error: authErrorMessage(error) };
  }
}

export async function updateAlertPreferencesAction(
  id: number,
  input: unknown,
  expectedUserId: string,
) {
  const parsed = preferencesSchema.safeParse(input);
  if (!parsed.success)
    return { ok: false, error: "Invalid alert preferences." } as const;

  const body =
    "frequency" in parsed.data
      ? { frequency: frequencyValues[parsed.data.frequency] }
      : parsed.data;

  return mutateAlert(
    `/alerts/${encodeURIComponent(id)}/preferences`,
    {
      method: "PATCH",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(body),
    },
    expectedUserId,
  );
}

export async function deleteAlertAction(id: number, expectedUserId: string) {
  return mutateAlert(
    `/alerts/${encodeURIComponent(id)}`,
    { method: "DELETE" },
    expectedUserId,
  );
}
