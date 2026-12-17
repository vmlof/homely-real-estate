"use server";

import { revalidatePath } from "next/cache";
import { AuthError, authErrorMessage } from "@/lib/api-errors";
import { Role } from "@/lib/auth/auth-types";
import { fetchWithAuth } from "@/lib/auth/fetch";
import type { ActionResult } from "@/lib/query/action-bridge";
import { getSession } from "@/lib/session";
import { residenceReviewSchema } from "./review-schema";

export async function submitResidenceReview(
  propertyId: number,
  input: unknown,
  expectedUserId: string,
): Promise<ActionResult<{ alreadyReviewed: boolean }>> {
  const review = residenceReviewSchema.safeParse(input);

  if (!review.success) {
    return { ok: false, error: review.error.issues[0].message };
  }

  const { title, rating, message } = review.data;
  const endpoint = `/tenants/properties/${encodeURIComponent(propertyId)}/review`;

  try {
    const session = await getSession();

    if (
      session?.user.role !== Role.Tenant ||
      session.user.id !== expectedUserId
    ) {
      return { ok: false, error: "A matching tenant session is required." };
    }

    try {
      await fetchWithAuth(endpoint);
      return { ok: true, alreadyReviewed: true };
    } catch (error) {
      if (!(error instanceof AuthError) || error.status !== 404) throw error;
    }

    await fetchWithAuth(endpoint, {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ title, rating, message }),
    });

    revalidatePath("/tenants/reviews");
    return { ok: true, alreadyReviewed: false };
  } catch (error) {
    return { ok: false, error: authErrorMessage(error) };
  }
}
