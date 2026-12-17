"use client";

import { useMutation, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";
import { useSession } from "@/features/auth/queries";
import { sessionKey, type SessionPayload } from "@/features/auth/session-key";
import { Role, type SessionUser } from "@/lib/auth/auth-types";
import { invokeAction } from "@/lib/query/action-bridge";
import type { ApplicationFormData } from "@/lib/schemas";
import {
  approveApplicationAction,
  createApplicationAction,
  denyApplicationAction,
} from "./actions";
import { managerApplicationsKey, tenantApplicationsKey } from "./keys";
import {
  ApplicationDecision,
  type ApplicationReviewDecision,
} from "./decisions";

type CreateApplicationInput = ApplicationFormData & { propertyId: number };

export function useCreateApplicationMutation() {
  const queryClient = useQueryClient();
  const session = useSession();

  const mutation = useMutation({
    mutationFn: ({
      input: { propertyId, ...form },
      user,
    }: {
      input: CreateApplicationInput;
      user: SessionUser;
    }) =>
      invokeAction(
        createApplicationAction(propertyId, form, user.id).catch(() => {
          throw new Error(
            "Unable to confirm submission. Please check your applications.",
          );
        }),
      ),
    onSuccess: (_result, { user }) => {
      const current =
        queryClient.getQueryData<SessionPayload>(sessionKey)?.user;
      if (current?.id !== user.id || current.role !== Role.Tenant) return;

      return queryClient.invalidateQueries({
        queryKey: tenantApplicationsKey(user),
        exact: true,
      });
    },
  });

  async function submit(input: CreateApplicationInput) {
    const user = session.data?.user;
    if (session.isError || user?.role !== Role.Tenant) {
      throw new Error(
        "A valid tenant session is required to submit an application.",
      );
    }

    return mutation.mutateAsync({ input, user });
  }

  return submit;
}

export function useReviewApplicationMutation(
  applicationId: number,
  user: SessionUser,
) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (decision: ApplicationReviewDecision) =>
      invokeAction(
        decision.kind === ApplicationDecision.Approve
          ? approveApplicationAction(applicationId, user.id, decision.terms)
          : denyApplicationAction(applicationId, user.id),
      ),
    onSuccess: (_result, decision) => {
      const current =
        queryClient.getQueryData<SessionPayload>(sessionKey)?.user;
      if (current?.id !== user.id || current.role !== user.role) return;

      toast.success(
        decision.kind === ApplicationDecision.Approve
          ? "Application approved."
          : "Application denied.",
      );
      return queryClient.invalidateQueries({
        queryKey: managerApplicationsKey(user),
        exact: true,
      });
    },
  });
}
