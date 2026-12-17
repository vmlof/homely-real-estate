"use client";

import { useMutation, useQueryClient } from "@tanstack/react-query";
import { sessionKey, type SessionPayload } from "@/features/auth/session-key";
import type { SessionUser } from "@/lib/auth/auth-types";
import { invokeAction } from "@/lib/query/action-bridge";
import { updateSettingsAction } from "./actions";
import { settingsKey } from "./keys";
import type { UpdateSettingsInput } from "./schema";

export function useUpdateSettingsMutation(user: SessionUser) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (input: UpdateSettingsInput) =>
      invokeAction(
        updateSettingsAction(input, user.id).catch(() => {
          throw new Error("We could not reach the service. Please try again.");
        }),
      ),
    onSuccess: async ({ settings }) => {
      const queryKey = settingsKey(user);
      await queryClient.cancelQueries({ queryKey, exact: true });

      const current =
        queryClient.getQueryData<SessionPayload>(sessionKey)?.user;
      if (current?.id === user.id && current.role === user.role) {
        queryClient.setQueryData(queryKey, settings);
      }
    },
  });
}
