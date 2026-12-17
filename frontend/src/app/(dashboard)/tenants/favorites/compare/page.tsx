import { dehydrate, HydrationBoundary } from "@tanstack/react-query";
import type { Metadata } from "next";
import { getExpenses } from "@/features/expenses/server/queries";
import FavoritesCompareView from "@/features/favorites/components/favorites-compare-view";
import { favoriteKeys } from "@/features/favorites/keys";
import { getFavorites } from "@/features/favorites/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { getQueryClient } from "@/lib/query/query-client";
import { requireUser } from "@/lib/session";

export const metadata: Metadata = { title: "Compare favorites" };

export default async function CompareFavoritesPage() {
  const user = await requireUser(Role.Tenant);
  const queryClient = getQueryClient();
  const [, expenseProfile] = await Promise.all([
    queryClient
      .query({
        queryKey: favoriteKeys.all(user),
        queryFn: async () => (await getFavorites()) ?? [],
      })
      .catch(() => undefined),
    getExpenses().catch(() => undefined),
  ]);

  return (
    <HydrationBoundary state={dehydrate(queryClient)}>
      <FavoritesCompareView
        key={user.id}
        accountId={user.id}
        today={new Date().toISOString().slice(0, 10)}
        currentMonthlyRent={expenseProfile?.selectedLease?.monthlyRent}
      />
    </HydrationBoundary>
  );
}
