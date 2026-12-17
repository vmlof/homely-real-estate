"use client";

import { queryOptions, useQuery } from "@tanstack/react-query";
import { useSession } from "@/features/auth/queries";
import { Role, type SessionUser } from "@/lib/auth/auth-types";
import { clientGet } from "@/lib/http/client-fetch";
import { privateScope } from "@/lib/query/query-keys";
import type { Lease } from "@/types";

const leaseKeys = {
  byProperty: (id: string, user?: SessionUser | null) =>
    [...privateScope(user), "leases", "property", id] as const,
};

function propertyLeasesOptions(id: string, user?: SessionUser | null) {
  return queryOptions({
    queryKey: leaseKeys.byProperty(id, user),
    queryFn: ({ signal }) =>
      clientGet<Lease[]>(
        `/api/leases/property/${encodeURIComponent(id)}`,
        signal,
      ),
    enabled: user?.role === Role.Manager,
  });
}

export function usePropertyLeases(id: string) {
  const { data: session } = useSession();
  return useQuery(propertyLeasesOptions(id, session?.user));
}
