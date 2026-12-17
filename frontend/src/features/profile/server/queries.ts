import "server-only";
import { fetchWithAuth } from "@/lib/auth/fetch";
import {
  currentUserSchema,
  settingsSchema,
  type SettingsFormData,
} from "../schema";

export async function getCurrentUserName(): Promise<string> {
  const response = await fetchWithAuth<unknown>("/users/me");
  const profile = currentUserSchema.safeParse(response);

  if (!profile.success) {
    throw new Error("Invalid user profile response.");
  }

  return profile.data.name;
}

export async function getUserSettings(): Promise<SettingsFormData> {
  const response = await fetchWithAuth<unknown>("/users/me/settings");
  return settingsSchema.parse(response);
}
