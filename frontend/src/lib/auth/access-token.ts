import "server-only";

import { JWTPayload, jwtVerify } from "jose";
import { Role, ValidClaims } from "./auth-types";
import { authConfig } from "./config";
import { AuthError, readBody } from "../api-errors";
import { parseSetCookie } from "set-cookie-parser";

interface RefreshCookieData {
  refreshToken: string;
  refreshExpiresAt: number;
}

export async function verifyAccessToken(response: Response) {
  const body = await readBody(response);
  if (!isValidResponse(body)) {
    throw new AuthError(502, "Invalid authentication response.");
  }

  const { accessToken } = body;
  const claims = await extractValidClaims(accessToken);
  const { refreshToken, refreshExpiresAt } = extractRefreshCookie(response);

  return {
    accessToken,
    refreshToken,
    accessExpiresAt: claims.exp * 1000,
    refreshExpiresAt,
    user: {
      id: claims.sub,
      email: claims.email,
      role: claims.role,
    },
  };
}


async function extractValidClaims(token: string): Promise<ValidClaims> {
  let payload: JWTPayload;

  try {
    const verified = await jwtVerify(token, authConfig.secretKey, {
      algorithms: ["HS256"],
      issuer: authConfig.issuer,
      audience: authConfig.audience,
    });
    payload = verified.payload;
  } catch {
    throw new AuthError(502, "Invalid access token.");
  }

  if (!isValidClaims(payload)) {
    throw new AuthError(502, "Invalid user data or token validity.");
  }

  return payload;
}

function extractRefreshCookie(response: Response): RefreshCookieData {
  const cookie = parseSetCookie(response.headers.getSetCookie(), {
    decodeValues: false,
  }).find((cookie) => cookie.name === "refreshToken");

  const { value: rawValue, maxAge } = cookie ?? {};

  if (
    !rawValue ||
    typeof maxAge !== "number" ||
    !Number.isSafeInteger(maxAge) ||
    maxAge <= 0
  ) {
    throw new AuthError(502, "Renewal cookie missing or invalid.");
  }

  try {
    return {
      refreshToken: decodeURIComponent(rawValue),
      refreshExpiresAt: Date.now() + maxAge * 1000,
    };
  } catch {
    throw new AuthError(502, "Invalid renewal cookie.");
  }
}


function isValidClaims(claims: JWTPayload): claims is ValidClaims {
  const { sub, email, role, exp, nbf } = claims;

  const hasValidIdentity =
    typeof sub === "string" &&
    sub.length > 0 &&
    typeof email === "string" &&
    email.length > 0 &&
    (role === Role.Manager || role === Role.Tenant);

  const hasValidTimestamps =
    typeof exp === "number" &&
    Number.isFinite(exp) &&
    (nbf === undefined || (typeof nbf === "number" && Number.isFinite(nbf)));

  return hasValidIdentity && hasValidTimestamps;
}

function isValidResponse(body: unknown): body is { accessToken: string } {
  return (
    typeof body === "object" &&
    body !== null &&
    "accessToken" in body &&
    typeof body.accessToken === "string"
  );
}
