import "server-only";

const secretKey = process.env.SECRET_KEY;
const issuer = process.env.JWT_ISSUER;
const audience = process.env.JWT_AUDIENCE;

if (!secretKey) throw new Error("secret key was not configured.");
const encodedKey = Buffer.from(secretKey, "base64");

if (encodedKey.toString("base64") !== secretKey || encodedKey.length < 32)
  throw new Error("secret key must be a Base64 key of at least 32 bytes.");

if (!issuer?.trim() || !audience?.trim())
  throw new Error("issue and audience must be configured.");

export const authConfig = {
  issuer,
  audience,
  secretKey: encodedKey,
};
