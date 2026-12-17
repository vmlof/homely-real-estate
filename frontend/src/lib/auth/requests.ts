import "server-only";
import { API_URL } from "../api";
import { responseError } from "../api-errors";
import { AuthRequestParams } from "./auth-types";

const AUTH_REQUEST_TIMEOUT_MS = 10_000;

export async function sendAuthRequest(params: AuthRequestParams) {
  const url = `${API_URL}/auth/${params.operation}`;
  const requestInit = buildAuthRequestInit(params);

  const response = await fetch(url, requestInit);

  if (!response.ok) {
    throw await responseError(response);
  }

  return response;
}

function buildAuthRequestInit(params: AuthRequestParams): RequestInit {
  const headers = new Headers();
  let body: string | undefined;

  switch (params.operation) {
    case "login":
    case "register":
      headers.set("Content-Type", "application/json");
      body = JSON.stringify(params.credentials);
      break;

    case "refresh-token":
      headers.set("Cookie", formatRefreshCookie(params.refreshToken));
      break;

    case "logout":
      if (params.refreshToken) {
        headers.set("Cookie", formatRefreshCookie(params.refreshToken));
      }
      break;
  }

  return {
    method: "POST",
    headers,
    body,
    cache: "no-store",
    redirect: "error",
    signal: AbortSignal.timeout(AUTH_REQUEST_TIMEOUT_MS),
  };
}

function formatRefreshCookie(token: string): string {
  return `refreshToken=${encodeURIComponent(token)}`;
}
