import "server-only";
import { getSession } from "../session";
import { AuthError, readBody, responseError } from "../api-errors";
import { API_URL } from "../api";
import z from "zod";

const DEFAULT_TIMEOUT_MS = 10_000;

const EndpointSchema = z
  .string()
  .startsWith("/")
  .refine((value) => !value.startsWith("//"))
  .refine((value) => !value.startsWith("/auth"))
  .regex(/^[^\\\r\n]*$/);

export async function fetchWithAuth<T>(
  endpoint: string,
  options: RequestInit = {},
): Promise<T | undefined> {
  validateEndpoint(endpoint);

  const session = await getSession();
  if (!session) {
    throw new AuthError(401, "Log in again to continue.");
  }

  const response = await executeWithTokenRefresh(
    endpoint,
    options,
    session.accessToken,
  );

  if (!response.ok) {
    throw await responseError(response);
  }

  return (await readBody(response)) as T | undefined;
}


async function executeWithTokenRefresh(
  endpoint: string,
  options: RequestInit,
  initialToken: string,
): Promise<Response> {
  const response = await requestWithToken(endpoint, options, initialToken);

  if (response.status !== 401) {
    return response;
  }

  const renewedSession = await getSession(initialToken);
  if (!renewedSession) {
    throw new AuthError(401, "Your session has expired. Please log in again.");
  }

  return requestWithToken(endpoint, options, renewedSession.accessToken);
}

function requestWithToken(
  endpoint: string,
  options: RequestInit,
  token: string,
) {
  const headers = new Headers(options.headers);
  headers.set("Authorization", `Bearer ${token}`);
  headers.delete("Cookie");

  return fetch(`${API_URL}${endpoint}`, {
    ...options,
    headers,
    cache: "no-store",
    redirect: "error",
    signal: options.signal ?? AbortSignal.timeout(DEFAULT_TIMEOUT_MS),
  });
}

function validateEndpoint(endpoint: string) {
  if (!EndpointSchema.safeParse(endpoint).success) {
    throw new Error("Invalid endpoint for the authenticated client.");
  }
}
