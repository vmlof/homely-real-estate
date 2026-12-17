"use server";

import { AuthError, authErrorMessage } from "@/lib/api-errors";
import { Role } from "@/lib/auth/auth-types";
import { fetchWithAuth } from "@/lib/auth/fetch";
import { getSession } from "@/lib/session";
import {
  createdTerminationSchema,
  createTerminationSchema,
  terminationDecisionSchema,
} from "./schemas";

type TerminationActionResult =
  { ok: true } | { ok: false; error: string; conflict?: boolean };

export async function createTerminationAction(
  leaseId: number,
  expectedUserId: string,
  input: unknown,
): Promise<TerminationActionResult> {
  const request = createTerminationSchema.safeParse(input);
  if (!Number.isSafeInteger(leaseId) || leaseId <= 0 || !request.success) {
    return {
      ok: false,
      error: "Choose a valid last day and enter at most 1000 characters.",
    };
  }

  try {
    const session = await getSession();
    if (
      session?.user.role !== Role.Tenant ||
      session.user.id !== expectedUserId
    ) {
      return { ok: false, error: "A matching tenant session is required." };
    }

    const response = await fetchWithAuth(
      `/tenants/leases/${leaseId}/termination-requests`,
      {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(request.data),
      },
    );
    if (!createdTerminationSchema.safeParse(response).success) {
      return {
        ok: false,
        error: "Unable to confirm the request. Refresh to check your history.",
      };
    }
    return { ok: true };
  } catch (error) {
    return {
      ok: false,
      error: authErrorMessage(error),
      conflict: error instanceof AuthError && error.status === 409,
    };
  }
}

export async function decideTerminationAction(
  requestId: number,
  expectedUserId: string,
  input: unknown,
): Promise<TerminationActionResult> {
  const decision = terminationDecisionSchema.safeParse(input);
  if (!Number.isSafeInteger(requestId) || requestId <= 0 || !decision.success) {
    return { ok: false, error: "Enter a valid decision and last day." };
  }

  try {
    const session = await getSession();
    if (
      session?.user.role !== Role.Manager ||
      session.user.id !== expectedUserId
    ) {
      return { ok: false, error: "A matching manager session is required." };
    }

    const { data } = decision;
    await fetchWithAuth(
      `/managers/lease-termination-requests/${requestId}/${data.kind}`,
      {
        method: "POST",
        ...(data.kind === "approve" && {
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ endDate: data.endDate }),
        }),
      },
    );

    return { ok: true };
  } catch (error) {
    return {
      ok: false,
      error: authErrorMessage(error),
      conflict: error instanceof AuthError && error.status === 409,
    };
  }
}
