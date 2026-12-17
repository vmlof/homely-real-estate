"use server";

import { z } from "zod";
import { authErrorMessage } from "@/lib/api-errors";
import { Role } from "@/lib/auth/auth-types";
import { fetchWithAuth } from "@/lib/auth/fetch";
import type { ActionResult } from "@/lib/query/action-bridge";
import { getSession } from "@/lib/session";

const inputSchema = z.object({
  expectedUserId: z.string().min(1),
  isFavorite: z.boolean(),
});

export async function setFavoriteAction(
  propertyId: number,
  input: unknown,
): Promise<ActionResult> {
  const parsed = inputSchema.safeParse(input);
  if (!parsed.success) return { ok: false, error: "Invalid favorite request." };

  const { expectedUserId, isFavorite } = parsed.data;

  try {
    const session = await getSession();

    if (
      session?.user.role !== Role.Tenant ||
      session.user.id !== expectedUserId
    ) {
      return { ok: false, error: "A matching tenant session is required." };
    }

    await fetchWithAuth<void>(
      `/tenants/favorites/${encodeURIComponent(propertyId)}`,
      {
        method: isFavorite ? "POST" : "DELETE",
      },
    );

    return { ok: true };
  } catch (error) {
    return { ok: false, error: authErrorMessage(error) };
  }
}
