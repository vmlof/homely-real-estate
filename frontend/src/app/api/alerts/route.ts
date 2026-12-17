import { AuthError, authErrorMessage } from "@/lib/api-errors";
import { fetchWithAuth } from "@/lib/auth/fetch";
import { NextResponse } from "next/server";

export async function GET() {
  const headers = { "Cache-Control": "no-store" };

  try {
    const alerts = await fetchWithAuth<unknown>("/alerts");

    if (!Array.isArray(alerts)) {
      return NextResponse.json(
        { description: "Invalid alerts response from the service." },
        { status: 502, headers },
      );
    }

    return NextResponse.json(alerts, { headers });
  } catch (error) {
    return NextResponse.json(
      { description: authErrorMessage(error) },
      { status: error instanceof AuthError ? error.status : 503, headers },
    );
  }
}
