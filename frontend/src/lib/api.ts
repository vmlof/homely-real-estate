import "server-only";

const ALLOWED_PROTOCOLS = new Set(["http:", "https:"]);
const EXPECTED_API_PATHNAME = "/api/v1";

export const API_URL = resolveApiUrl(process.env.API_URL);

function resolveApiUrl(rawUrl: string | undefined): string {
  if (!rawUrl) {
    throw new Error("API_URL was not configured.");
  }

  if (rawUrl.trim() !== rawUrl) {
    throw new Error("API_URL must not contain leading or trailing whitespace.");
  }

  const parsedUrl = parseAbsoluteUrl(rawUrl);

  if (!isValidApiEndpoint(parsedUrl)) {
    throw new Error(
      `API_URL must use http/https and end in ${EXPECTED_API_PATHNAME} without a trailing slash, query, hash, or credentials.`,
    );
  }

  return rawUrl;
}

function parseAbsoluteUrl(rawUrl: string): URL {
  try {
    return new URL(rawUrl);
  } catch {
    throw new Error("API_URL must be a valid absolute URL.");
  }
}

function isValidApiEndpoint(url: URL): boolean {
  const hasAllowedProtocol = ALLOWED_PROTOCOLS.has(url.protocol);
  const hasNoCredentials = !url.username && !url.password;
  const hasNoQueryOrHash = !url.search && !url.hash;
  const hasExpectedPath = url.pathname === EXPECTED_API_PATHNAME;

  return (
    hasAllowedProtocol &&
    hasNoCredentials &&
    hasNoQueryOrHash &&
    hasExpectedPath
  );
}
