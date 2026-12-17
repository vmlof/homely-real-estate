"use client";

import { queryOptions, useQuery } from "@tanstack/react-query";
import { clientGet } from "@/lib/http/client-fetch";
import { sessionKey, type SessionPayload } from "./session-key";

const sessionOptions = queryOptions({
  queryKey: sessionKey,
  queryFn: ({ signal }) =>
    clientGet<SessionPayload>("/api/auth/session", signal),
  refetchOnWindowFocus: true,
  refetchOnReconnect: true,
});

export function useSession(poll = false) {
  return useQuery({
    ...sessionOptions,
    refetchInterval: poll ? 60_000 : false,
  });
}
