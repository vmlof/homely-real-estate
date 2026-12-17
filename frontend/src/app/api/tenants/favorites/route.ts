import { NextResponse } from "next/server";
import { fetchWithAuth } from "@/lib/auth/fetch";
import { AuthError, authErrorMessage } from "@/lib/api-errors";

export async function GET() {
  const headers = { "Cache-Control": "no-store" };

  try {
    const favorites = await fetchWithAuth<unknown>("/tenants/favorites");

    if (!Array.isArray(favorites)) {
      return NextResponse.json(
        { description: "Invalid favorites response from the service." },
        { status: 502, headers },
      );
    }

    return NextResponse.json(favorites, { headers });
  } catch (error) {
    return NextResponse.json(
      { description: authErrorMessage(error) },
      { status: error instanceof AuthError ? error.status : 503, headers },
    );
  }
}
