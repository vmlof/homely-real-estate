"use client";

import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import { toast } from "sonner";
import { sessionKey, type SessionPayload } from "@/features/auth/session-key";
import { propertyKeys } from "@/features/properties/queries";
import { responseError } from "@/lib/api-errors";
import { Role, type SessionUser } from "@/lib/auth/auth-types";
import { privateScope } from "@/lib/query/query-keys";
import { managerInsightKeys } from "./keys";
import type { UpdatePropertyPricePayload } from "./types";

export function useUpdatePropertyPriceMutation(
  propertyId: number,
  user: SessionUser,
) {
  const queryClient = useQueryClient();
  const router = useRouter();

  function matchesManager() {
    const current = queryClient.getQueryData<SessionPayload>(sessionKey)?.user;
    return current?.id === user.id && current.role === Role.Manager;
  }

  return useMutation({
    mutationFn: async (payload: UpdatePropertyPricePayload) => {
      if (!matchesManager()) throw new Error("A manager session is required.");
      const response = await fetch(
        `/api/managers/properties/${propertyId}/price`,
        {
          method: "PATCH",
          credentials: "same-origin",
          headers: {
            "Content-Type": "application/json",
            "X-Account-Id": user.id,
          },
          body: JSON.stringify(payload),
        },
      );
      if (!response.ok) throw await responseError(response);
    },
    onSuccess: async () => {
      if (!matchesManager()) return;
      toast.success("Monthly rent updated.");
      router.refresh();
      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: managerInsightKeys.listingHealth(user),
        }),
        queryClient.invalidateQueries({
          queryKey: managerInsightKeys.portfolio(user),
        }),
        queryClient.invalidateQueries({
          queryKey: [...privateScope(user), "properties"],
        }),
        queryClient.invalidateQueries({ queryKey: propertyKeys.lists() }),
        queryClient.invalidateQueries({
          queryKey: propertyKeys.detail(String(propertyId)),
        }),
      ]);
    },
    onError: (error) => {
      if (matchesManager()) toast.error(error.message);
    },
  });
}
