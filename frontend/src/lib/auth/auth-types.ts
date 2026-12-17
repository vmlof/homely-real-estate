import { JWTPayload } from "jose";

export interface TokenSet {
  accessToken: string;
  refreshToken: string;
  accessExpiresAt: number;
  refreshExpiresAt: number;
  user: SessionUser;
}

export type ValidClaims = JWTPayload & {
  sub: string;
  email: string;
  role: SessionUser["role"];
  exp: number;
};

export enum Role {
  Manager = "Manager",
  Tenant = "Tenant",
}

export interface SessionUser {
  id: string;
  email: string;
  role: Role;
}

type LoginCredentials = {
  email: string;
  password: string;
};

type RegisterCredentials = LoginCredentials & {
  username: string;
  phoneNumber: string;
  confirmPassword: string;
  role: number;
};

export type AuthRequestParams =
  | { operation: "login"; credentials: LoginCredentials }
  | { operation: "register"; credentials: RegisterCredentials }
  | { operation: "refresh-token"; refreshToken: string }
  | { operation: "logout"; refreshToken?: string };
