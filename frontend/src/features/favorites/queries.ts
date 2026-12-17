"use client";

import { queryOptions, useQuery } from "@tanstack/react-query";
import { useSession } from "@/features/auth/queries";
import { Role, type SessionUser } from "@/lib/auth/auth-types";
import { clientGet } from "@/lib/http/client-fetch";
import type { FavoriteProperty } from "@/types";
import { favoriteKeys } from "./keys";

function favoritesOptions(user?: SessionUser | null) {
  return queryOptions({
    queryKey: favoriteKeys.all(user),
    queryFn: ({ signal }) =>
      clientGet<FavoriteProperty[]>("/api/tenants/favorites", signal),
    enabled: user?.role === Role.Tenant,
  });
}

export function useFavorites() {
  const session = useSession();
  const user = session.data?.user;
  const query = useQuery(favoritesOptions(user));

  return {
    ...query,
    isTenant: user?.role === Role.Tenant,
    accountId: user?.id,
    isInitializing: session.isPending,
    sessionError: session.isError,
  };
}
