import { fetchWithAuth } from "@/lib/auth/fetch";
import { AuthError, authErrorMessage } from "@/lib/api-errors";
import { NextResponse } from "next/server";

type Context = {
  params: Promise<{ id: string }>;
};

export async function GET(_request: Request, { params }: Context) {
  const { id } = await params;
  const headers = { "Cache-Control": "no-store" };

  try {
    const property = await fetchWithAuth<unknown>(
      `/managers/properties/${encodeURIComponent(id)}`,
    );

    return NextResponse.json(property, { headers });
  } catch (error) {
    return NextResponse.json(
      { description: authErrorMessage(error) },
      { status: error instanceof AuthError ? error.status : 503, headers },
    );
  }
}
