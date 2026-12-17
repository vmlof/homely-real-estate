"use client";

import { useMutation, useQueryClient } from "@tanstack/react-query";
import { logout } from "@/features/auth/actions";
import { privateRootKey } from "@/lib/query/query-keys";
import { sessionKey, type SessionPayload } from "./session-key";

export function broadcastAuthChange() {
  if (typeof BroadcastChannel === "undefined") return;

  const channel = new BroadcastChannel("homely-auth");
  channel.postMessage("changed");
  channel.close();
}

export function useLogoutMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async () => {
      const result = await logout();
      if (result?.error) throw new Error(result.error);
    },
    onSettled: async () => {
      await queryClient.cancelQueries({ queryKey: sessionKey, exact: true });
      queryClient.setQueryData<SessionPayload>(sessionKey, { user: null });

      const privateQueries = { queryKey: privateRootKey };
      await queryClient.cancelQueries(privateQueries);
      queryClient.removeQueries(privateQueries);
      broadcastAuthChange();
    },
  });
}
