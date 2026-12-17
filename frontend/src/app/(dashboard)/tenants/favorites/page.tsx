import { dehydrate, HydrationBoundary } from "@tanstack/react-query";
import { favoriteKeys } from "@/features/favorites/keys";
import { getFavorites } from "@/features/favorites/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { getQueryClient } from "@/lib/query/query-client";
import { requireUser } from "@/lib/session";
import FavoritesList from "./FavoritesList";

export default async function Favorites() {
  const user = await requireUser(Role.Tenant);
  const queryClient = getQueryClient();
  await queryClient.prefetchQuery({
    queryKey: favoriteKeys.all(user),
    queryFn: async () => (await getFavorites()) ?? [],
  });

  return (
    <HydrationBoundary state={dehydrate(queryClient)}>
      <FavoritesList />
    </HydrationBoundary>
  );
}
