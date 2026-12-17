"use client";

import {
  useIsMutating,
  useMutation,
  useQueryClient,
} from "@tanstack/react-query";
import { useSession } from "@/features/auth/queries";
import { sessionKey, type SessionPayload } from "@/features/auth/session-key";
import { Role } from "@/lib/auth/auth-types";
import { invokeAction } from "@/lib/query/action-bridge";
import type { FavoriteProperty } from "@/types";
import { setFavoriteAction } from "./actions";
import { favoriteKeys } from "./keys";

type FavoriteInput = { propertyId: number; isFavorite: boolean };
type FavoriteChange = FavoriteInput & {
  expectedUserId: string;
  queryKey: ReturnType<typeof favoriteKeys.all>;
};

export function useToggleFavoriteMutation() {
  const queryClient = useQueryClient();
  const { data: session } = useSession();
  const user = session?.user;
  const queryKey = favoriteKeys.all(user);
  const mutationKey = [...queryKey, "toggle"] as const;
  const pending = useIsMutating({ mutationKey, exact: true }) > 0;

  function isCurrentAccount(expectedUserId: string) {
    const currentUser =
      queryClient.getQueryData<SessionPayload>(sessionKey)?.user;
    return (
      currentUser?.id === expectedUserId && currentUser.role === Role.Tenant
    );
  }

  const mutation = useMutation({
    mutationKey,
    mutationFn: ({ expectedUserId, propertyId, isFavorite }: FavoriteChange) =>
      invokeAction(
        setFavoriteAction(propertyId, { expectedUserId, isFavorite }),
      ),
    onMutate: async ({ queryKey, propertyId, isFavorite, expectedUserId }) => {
      if (isFavorite) return;

      await queryClient.cancelQueries({ queryKey, exact: true });
      if (!isCurrentAccount(expectedUserId)) return;

      const favorites = queryClient.getQueryData<FavoriteProperty[]>(queryKey);
      const index =
        favorites?.findIndex((property) => property.id === propertyId) ?? -1;
      const removed = favorites?.[index];
      if (!removed || !favorites) return;

      queryClient.setQueryData(
        queryKey,
        favorites.filter(({ id }) => id !== propertyId),
      );
      return { removed, index };
    },
    onError: (_error, { queryKey, expectedUserId }, context) => {
      if (!context || !isCurrentAccount(expectedUserId)) return;

      queryClient.setQueryData<FavoriteProperty[]>(queryKey, (favorites) => {
        if (
          !favorites ||
          favorites.some(({ id }) => id === context.removed.id)
        ) {
          return favorites;
        }

        return favorites.toSpliced(context.index, 0, context.removed);
      });
    },
    onSettled: (_data, _error, { queryKey, expectedUserId }) => {
      if (!isCurrentAccount(expectedUserId)) return;

      return queryClient.invalidateQueries({ queryKey, exact: true });
    },
  });

  function toggle(input: FavoriteInput) {
    if (
      user?.role !== Role.Tenant ||
      queryClient.isMutating({ mutationKey, exact: true }) > 0
    )
      return;

    mutation.mutate({ ...input, expectedUserId: user.id, queryKey });
  }

  return { toggle, isPending: pending, isError: mutation.isError };
}
