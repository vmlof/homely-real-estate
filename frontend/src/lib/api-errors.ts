const ERROR_DETAIL_KEYS = ["description", "detail", "title"] as const;

const ERROR_MESSAGES = {
  rateLimited: "Too many attempts. Please wait a minute before trying again.",
  serverUnavailable: "Service temporarily unavailable. Please try again.",
  unauthorized:
    "Invalid session or incorrect credentials. Please log in again.",
  fallback: "The request could not be completed.",
  networkFailure: "We were unable to connect to the service. Please try again.",
} as const;

export class AuthError extends Error {
  constructor(
    public readonly status: number,
    message: string,
    public readonly code?: string,
  ) {
    super(message);
    this.name = "AuthError";
  }
}

export async function readBody(response: Response): Promise<unknown> {
  const text = await response.text();
  if (!text) return undefined;

  try {
    return JSON.parse(text);
  } catch {
    return undefined;
  }
}

export async function responseError(response: Response): Promise<AuthError> {
  const { status } = response;

  if (status === 429) {
    return new AuthError(429, ERROR_MESSAGES.rateLimited);
  }

  if (status >= 500) {
    return new AuthError(status, ERROR_MESSAGES.serverUnavailable);
  }

  const body = await readBody(response);
  const code =
    isRecord(body) && typeof body.code === "string" ? body.code : undefined;
  const apiMessage = extractApiErrorMessage(body);

  if (apiMessage) {
    return new AuthError(status, apiMessage, code);
  }

  const fallbackMessage =
    status === 401 ? ERROR_MESSAGES.unauthorized : ERROR_MESSAGES.fallback;

  return new AuthError(status, fallbackMessage);
}

export function authErrorMessage(error: unknown): string {
  return error instanceof AuthError
    ? error.message
    : ERROR_MESSAGES.networkFailure;
}

function extractApiErrorMessage(body: unknown): string | undefined {
  if (!isRecord(body)) {
    return undefined;
  }

  if (isRecord(body.errors)) {
    const validationMessages = Object.values(body.errors)
      .flat()
      .filter((value): value is string => typeof value === "string");

    if (validationMessages.length > 0) {
      return validationMessages.join(" ");
    }
  }

  for (const key of ERROR_DETAIL_KEYS) {
    const value = body[key];
    if (typeof value === "string" && value.length > 0) {
      return value;
    }
  }

  return undefined;
}

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === "object" && value !== null && !Array.isArray(value);
}
