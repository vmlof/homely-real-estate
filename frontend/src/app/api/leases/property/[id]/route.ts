import { fetchWithAuth } from "@/lib/auth/fetch";
import { AuthError, authErrorMessage } from "@/lib/api-errors";
import { NextResponse } from "next/server";

type Props = {
  params: Promise<{ id: string }>;
};

export async function GET(_request: Request, { params }: Props) {
  const { id } = await params;
  const headers = { "Cache-Control": "no-store" };

  try {
    const leases = await fetchWithAuth<unknown>(
      `/leases/property/${encodeURIComponent(id)}`,
    );

    if (!Array.isArray(leases)) {
      return NextResponse.json(
        { description: "Invalid leases response from the service." },
        { status: 502, headers },
      );
    }

    return NextResponse.json(leases, { headers });
  } catch (error) {
    return NextResponse.json(
      { description: authErrorMessage(error) },
      { status: error instanceof AuthError ? error.status : 503, headers },
    );
  }
}
