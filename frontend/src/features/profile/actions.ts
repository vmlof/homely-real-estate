"use server";

import { authErrorMessage } from "@/lib/api-errors";
import { getSession } from "@/lib/session";
import { updateSettingsSchema, type SettingsFormData } from "./schema";
import {
  InvalidSettingsResponseError,
  updateUserSettings,
} from "./server/mutations";

type UpdateSettingsResult =
  { ok: true; settings: SettingsFormData } | { ok: false; error: string };

export async function updateSettingsAction(
  input: unknown,
  expectedUserId: string,
): Promise<UpdateSettingsResult> {
  const parsed = updateSettingsSchema.safeParse(input);

  if (!parsed.success) {
    return {
      ok: false,
      error: parsed.error.issues[0]?.message ?? "Invalid settings.",
    };
  }

  try {
    const session = await getSession();

    if (!session || session.user.id !== expectedUserId) {
      return {
        ok: false,
        error: "A matching session is required to save settings.",
      };
    }

    const settings = await updateUserSettings(parsed.data);
    return { ok: true, settings };
  } catch (error) {
    if (error instanceof InvalidSettingsResponseError) {
      return {
        ok: false,
        error: "The service returned an invalid settings response.",
      };
    }
    return { ok: false, error: authErrorMessage(error) };
  }
}
