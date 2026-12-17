import "server-only";

import { API_URL } from "@/lib/api";
import { getNotificationSession, noStoreHeaders } from "./session";

const hubPath = "/hubs/notifications";
const pollTimeoutMs = 105_000;
const requestTimeoutMs = 15_000;

export async function proxyNotificationHub(
  request: Request,
  operation: "negotiate" | "transport",
): Promise<Response> {
  const session = await getNotificationSession(request);
  if (session instanceof Response) return session;

  const upstreamUrl = new URL(
    operation === "negotiate" ? `${hubPath}/negotiate` : hubPath,
    API_URL,
  );

  const queryKey = operation === "negotiate" ? "negotiateVersion" : "id";
  const queryValue = new URL(request.url).searchParams.get(queryKey);

  if (queryValue !== null) upstreamUrl.searchParams.set(queryKey, queryValue);

  try {
    const contentType = request.headers.get("content-type");
    const body =
      operation === "transport" && request.method === "POST"
        ? await request.arrayBuffer()
        : undefined;
    const timeout = request.method === "GET" ? pollTimeoutMs : requestTimeoutMs;
    const signal = AbortSignal.any([
      request.signal,
      AbortSignal.timeout(timeout),
    ]);

    const send = (token: string) =>
      fetch(upstreamUrl, {
        method: request.method,
        headers: {
          Authorization: `Bearer ${token}`,
          ...(contentType ? { "Content-Type": contentType } : {}),
        },
        body,
        signal,
        cache: "no-store",
        redirect: "error",
      });

    let response = await send(session.accessToken);

    if (response.status === 401) {
      await response.body?.cancel();
      const renewed = await getNotificationSession(request, session.accessToken);
      if (renewed instanceof Response) return renewed;
      response = await send(renewed.accessToken);
    }

    const headers = new Headers(noStoreHeaders);
    const responseType = response.headers.get("content-type");

    if (responseType) headers.set("Content-Type", responseType);
    return new Response(response.body, { status: response.status, headers });
  } catch {
    return Response.json(
      { description: "The notification service is unavailable." },
      { status: 503, headers: noStoreHeaders },
    );
  }
}
