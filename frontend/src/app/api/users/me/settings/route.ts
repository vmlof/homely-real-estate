import { NextResponse } from "next/server";
import { ZodError } from "zod";
import { getUserSettings } from "@/features/profile/server/queries";
import { AuthError, authErrorMessage } from "@/lib/api-errors";
import { getSession } from "@/lib/session";

const headers = { "Cache-Control": "no-store" };

export async function GET() {
  try {
    const session = await getSession();
    if (!session) throw new AuthError(401, "Log in again to continue.");

    const settings = await getUserSettings();
    return NextResponse.json({ accountId: session.user.id, settings }, { headers });
  } catch (error) {
    if (error instanceof ZodError) {
      return NextResponse.json(
        { description: "Invalid settings response from the service." },
        { headers, status: 502 },
      );
    }

    return NextResponse.json(
      { description: authErrorMessage(error) },
      { headers, status: error instanceof AuthError ? error.status : 503 },
    );
  }
}
