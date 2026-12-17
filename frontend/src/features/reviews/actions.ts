"use server";

import { revalidatePath } from "next/cache";
import { residenceReviewSchema } from "@/features/residences/review-schema";
import { AuthError, authErrorMessage } from "@/lib/api-errors";
import { Role } from "@/lib/auth/auth-types";
import { fetchWithAuth } from "@/lib/auth/fetch";
import type { ActionResult } from "@/lib/query/action-bridge";
import { getSession } from "@/lib/session";

async function verifyTenant(expectedUserId: string) {
  const session = await getSession();
  if (
    session?.user.role !== Role.Tenant ||
    session.user.id !== expectedUserId
  ) {
    throw new AuthError(403, "A matching tenant session is required.");
  }
}

export async function updateTenantReview(
  propertyId: number,
  input: unknown,
  expectedUserId: string,
): Promise<ActionResult> {
  const review = residenceReviewSchema.safeParse(input);
  if (!review.success) {
    return { ok: false, error: review.error.issues[0].message };
  }

  const { title, rating, message } = review.data;
  try {
    await verifyTenant(expectedUserId);
    await fetchWithAuth(
      `/tenants/properties/${encodeURIComponent(propertyId)}/review?updateOnly=true`,
      {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ title: title ?? "", rating, message }),
      },
    );
    revalidatePath("/tenants/reviews");
    return { ok: true };
  } catch (error) {
    return { ok: false, error: authErrorMessage(error) };
  }
}

export async function removeTenantReview(
  propertyId: number,
  expectedUserId: string,
): Promise<ActionResult> {
  try {
    await verifyTenant(expectedUserId);
    await fetchWithAuth(
      `/tenants/properties/${encodeURIComponent(propertyId)}/review`,
      {
        method: "DELETE",
      },
    );
  } catch (error) {
    if (!(
      error instanceof AuthError &&
      error.status === 404 &&
      error.code === "Review.NotFound"
    )) {
      return { ok: false, error: authErrorMessage(error) };
    }
  }

  revalidatePath("/tenants/reviews");
  return { ok: true };
}
