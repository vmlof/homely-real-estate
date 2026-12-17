import { NextResponse } from "next/server";
import { ZodError } from "zod";
import { getManagerApplications } from "@/features/applications/server/queries";
import { AuthError, authErrorMessage } from "@/lib/api-errors";
import { Role } from "@/lib/auth/auth-types";
import { getSession } from "@/lib/session";

const headers = { "Cache-Control": "no-store" };

export async function GET() {
  try {
    const session = await getSession();

    if (!session) throw new AuthError(401, "Log in again to continue.");

    if (session.user.role !== Role.Manager) {
      throw new AuthError(403, "A manager session is required.");
    }

    const applications = await getManagerApplications();

    return NextResponse.json(
      { accountId: session.user.id, applications },
      { headers },
    );
  } catch (error) {
    if (error instanceof ZodError) {
      return NextResponse.json(
        { description: "Invalid applications response from the service." },
        { headers, status: 502 },
      );
    }

    return NextResponse.json(
      { description: authErrorMessage(error) },
      { headers, status: error instanceof AuthError ? error.status : 503 },
    );
  }
}
