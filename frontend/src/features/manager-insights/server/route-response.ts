import "server-only";
import { NextResponse } from "next/server";
import { ZodError } from "zod";
import { AuthError, authErrorMessage } from "@/lib/api-errors";
import { Role } from "@/lib/auth/auth-types";
import { getSession } from "@/lib/session";

const headers = { "Cache-Control": "no-store" };

export async function managerInsightResponse(
  execute: (accountId: string) => Promise<unknown>,
) {
  try {
    const session = await getSession();
    if (!session) throw new AuthError(401, "Log in again to continue.");
    if (session.user.role !== Role.Manager) {
      throw new AuthError(403, "A manager session is required.");
    }

    const data = await execute(session.user.id);
    return data === undefined
      ? new NextResponse(null, { headers, status: 204 })
      : NextResponse.json({ accountId: session.user.id, data }, { headers });
  } catch (error) {
    if (error instanceof ZodError) {
      return NextResponse.json(
        { description: "Invalid manager insights response from the service." },
        { headers, status: 502 },
      );
    }

    return NextResponse.json(
      { description: authErrorMessage(error) },
      { headers, status: error instanceof AuthError ? error.status : 503 },
    );
  }
}
