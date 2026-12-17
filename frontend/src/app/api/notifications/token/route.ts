import {
  getNotificationSession,
  noStoreHeaders,
} from "@/features/notifications/server/session";
import { getPublicHubUrl } from "@/features/notifications/protocol";

export const runtime = "nodejs";

export async function GET(request: Request) {
  if (!getPublicHubUrl()) {
    return new Response(null, { status: 404, headers: noStoreHeaders });
  }

  const session = await getNotificationSession(request);
  if (session instanceof Response) return session;

  return Response.json(
    { accessToken: session.accessToken },
    { headers: noStoreHeaders },
  );
}
