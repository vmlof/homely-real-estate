import "server-only";

import { AuthError, authErrorMessage } from "@/lib/api-errors";
import { getSession } from "@/lib/session";
import { notificationAccountHeader } from "../protocol";

export const noStoreHeaders = { "Cache-Control": "no-store" };

export async function getNotificationSession(
  request: Request,
  rejectedToken?: string,
) {
  const account = request.headers.get(notificationAccountHeader);
  if (!account || request.headers.get("sec-fetch-site") === "cross-site") {
    return new Response(null, { status: 403, headers: noStoreHeaders });
  }

  try {
    const session = await getSession(rejectedToken);
    if (!session) {
      return new Response(null, { status: 401, headers: noStoreHeaders });
    }
    if (account !== `${session.user.id}:${session.user.role}`) {
      return new Response(null, { status: 403, headers: noStoreHeaders });
    }

    return session;
  } catch (error) {
    return Response.json(
      { description: authErrorMessage(error) },
      {
        status: error instanceof AuthError ? error.status : 503,
        headers: noStoreHeaders,
      },
    );
  }
}
