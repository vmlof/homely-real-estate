"use server";

import { Role } from "@/lib/auth/auth-types";
import { fetchWithAuth } from "@/lib/auth/fetch";
import { authErrorMessage } from "@/lib/api-errors";
import type { ActionResult } from "@/lib/query/action-bridge";
import { applicationSchema } from "@/lib/schemas";
import { getSession } from "@/lib/session";
import {
  ApplicationDecision,
  type ApplicationReviewDecision,
} from "./decisions";
import { approvalTermsSchema } from "./schema";

type CreateApplicationResult =
  { ok: true; id: number } | { ok: false; error: string };

export async function createApplicationAction(
  propertyId: number,
  input: unknown,
  expectedUserId: string,
): Promise<CreateApplicationResult> {
  const request = applicationSchema.safeParse(input);
  if (!request.success) {
    return { ok: false, error: request.error.issues[0].message };
  }

  try {
    const session = await getSession();

    if (
      session?.user.role !== Role.Tenant ||
      session.user.id !== expectedUserId
    ) {
      return { ok: false, error: "A matching tenant session is required." };
    }

    const id = await fetchWithAuth<number>("/tenants/applications", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        ...request.data,
        propertyId,
        preferredMoveInDate: request.data.preferredMoveInDate || undefined,
      }),
    });

    if (id === undefined) {
      return {
        ok: false,
        error: "Unable to confirm submission. Please check your applications.",
      };
    }

    return { ok: true, id };
  } catch (error) {
    return { ok: false, error: authErrorMessage(error) };
  }
}

export async function approveApplicationAction(
  applicationId: number,
  expectedUserId: string,
  input: unknown,
): Promise<ActionResult> {
  const terms = approvalTermsSchema.safeParse(input);
  if (!terms.success) {
    return { ok: false, error: terms.error.issues[0].message };
  }

  return reviewApplication(applicationId, expectedUserId, {
    kind: ApplicationDecision.Approve,
    terms: terms.data,
  });
}

export async function denyApplicationAction(
  applicationId: number,
  expectedUserId: string,
): Promise<ActionResult> {
  return reviewApplication(applicationId, expectedUserId, {
    kind: ApplicationDecision.Deny,
  });
}

async function reviewApplication(
  applicationId: number,
  expectedUserId: string,
  decision: ApplicationReviewDecision,
): Promise<ActionResult> {
  try {
    const session = await getSession();

    if (
      session?.user.role !== Role.Manager ||
      session.user.id !== expectedUserId
    ) {
      return { ok: false, error: "A matching manager session is required." };
    }

    await fetchWithAuth<void>(
      `/managers/applications/${encodeURIComponent(applicationId)}/${decision.kind}`,
      {
        method: "POST",
        ...(decision.kind === ApplicationDecision.Approve && {
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify(decision.terms),
        }),
      },
    );
  } catch (error) {
    return { ok: false, error: authErrorMessage(error) };
  }

  return { ok: true };
}
