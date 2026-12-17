"use client";

import { useMutation, useQueryClient } from "@tanstack/react-query";
import { invokeAction } from "@/lib/query/action-bridge";
import { createPropertyAction } from "./actions";
import { propertyKeys } from "./queries";
import type { CreatePropertyFormData } from "./schema";

export function useCreatePropertyMutation() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ data, photos }: { data: CreatePropertyFormData; photos: File[] }) =>
      invokeAction(createPropertyAction(data, photos).catch(() => {
        throw new Error(
          "Unable to confirm the submission. Check your properties before trying again.",
        );
      })),
    onSuccess: () =>
      queryClient.invalidateQueries({ queryKey: propertyKeys.lists() }),
  });
}
