"use client";

import { queryOptions } from "@tanstack/react-query";
import type { SessionUser } from "@/lib/auth/auth-types";
import { ApiError } from "@/lib/http/api-error";
import { clientGet } from "@/lib/http/client-fetch";
import { settingsKey } from "./keys";
import type { SettingsFormData } from "./schema";

interface ClientGet {
  accountId: string;
  settings: SettingsFormData;
}

export function settingsOptions(user: SessionUser) {
  return queryOptions({
    queryKey: settingsKey(user),
    queryFn: async ({ signal }) => {
      const { accountId, settings } = await clientGet<ClientGet>(
        "/api/users/me/settings",
        signal,
      );

      if (accountId !== user.id)
        throw new ApiError(403, "The session changed.");

      return settings;
    },
  });
}
