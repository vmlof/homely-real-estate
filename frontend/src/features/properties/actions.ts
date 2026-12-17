"use server";

import { revalidatePath } from "next/cache";
import { z } from "zod";
import { fetchWithAuth } from "@/lib/auth/fetch";
import { Role } from "@/lib/auth/auth-types";
import { authErrorMessage } from "@/lib/api-errors";
import { getSession } from "@/lib/session";
import { geocodePropertyAddress } from "./geocode";
import { propertyPhotosSchema } from "./photos";
import { toCreatePropertyFormData } from "./request";
import { createPropertyFormSchema } from "./schema";

type CreatePropertyResult =
  { ok: true; id: number } | { ok: false; error: string };

const responseSchema = z.union([
  z.number(),
  z.object({ id: z.number() }).transform(({ id }) => id),
]);

export async function createPropertyAction(
  input: unknown,
  photos: unknown,
): Promise<CreatePropertyResult> {
  const form = createPropertyFormSchema.safeParse(input);

  if (!form.success) {
    return { ok: false, error: form.error.issues[0].message };
  }

  const files = propertyPhotosSchema.safeParse(photos);

  if (!files.success) {
    return { ok: false, error: files.error.issues[0].message };
  }

  try {
    const session = await getSession();

    if (session?.user.role !== Role.Manager) {
      return { ok: false, error: "A manager session is required." };
    }

    const coordinates = await geocodePropertyAddress(form.data).catch(
      () => undefined,
    );

    if (coordinates === undefined) {
      return {
        ok: false,
        error: "Unable to verify the address. Please try again.",
      };
    }
    if (coordinates === null) {
      return {
        ok: false,
        error: "Address not found. Check the address and try again.",
      };
    }

    const body = await fetchWithAuth<unknown>("/properties", {
      method: "POST",
      body: toCreatePropertyFormData(form.data, coordinates, files.data),
    });

    const response = responseSchema.safeParse(body);

    if (!response.success) {
      return {
        ok: false,
        error: "Unable to confirm creation. Please check your properties.",
      };
    }

    revalidatePath("/managers/properties");
    return { ok: true, id: response.data };
  } catch (error) {
    return { ok: false, error: authErrorMessage(error) };
  }
}
