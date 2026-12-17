import "server-only";
import { fetchWithAuth } from "@/lib/auth/fetch";
import {
  settingsSchema,
  type SettingsFormData,
  type UpdateSettingsInput,
} from "../schema";

export class InvalidSettingsResponseError extends Error {}

export async function updateUserSettings(
  input: UpdateSettingsInput,
): Promise<SettingsFormData> {
  const response = await fetchWithAuth<unknown>("/users/me/settings", {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(input),
  });

  const saved = settingsSchema.safeParse(response);
  if (!saved.success) throw new InvalidSettingsResponseError();
  return saved.data;
}
