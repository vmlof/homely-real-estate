"use server";

import { z } from "zod";
import { loginSchema, registerSchema } from "./schema";
import { createSession, destroySession } from "@/lib/session";
import { sendAuthRequest } from "@/lib/auth/requests";
import { verifyAccessToken } from "@/lib/auth/access-token";
import { safeReturnTo } from "@/lib/navigation";
import { Role } from "@/lib/auth/auth-types";
import { authErrorMessage } from "@/lib/api-errors";
import { redirect } from "next/navigation";

type RegisterFields = keyof z.input<typeof registerSchema>;

export interface AuthActionState {
  errors?: Partial<Record<RegisterFields, string[]>>;
  message?: string | null;
}

export async function login(
  _prevState: AuthActionState,
  formData: FormData,
): Promise<AuthActionState> {
  const parsed = loginSchema.safeParse({
    email: formData.get("email"),
    password: formData.get("password"),
  });

  if (!parsed.success) {
    return {
      errors: z.flattenError(parsed.error).fieldErrors,
      message: "Check your email and password.",
    };
  }

  let destination: string;

  try {
    await destroySession();

    const response = await sendAuthRequest({
      operation: "login",
      credentials: parsed.data,
    });
    const tokens = await verifyAccessToken(response);

    await createSession(tokens);
    destination = safeReturnTo(formData.get("returnTo"), tokens.user.role);
  } catch (error) {
    return { message: authErrorMessage(error) };
  }

  redirect(destination);
}

export async function register(
  _prevState: AuthActionState,
  formData: FormData,
): Promise<AuthActionState> {
  const parsed = registerSchema.safeParse({
    username: formData.get("username"),
    email: formData.get("email"),
    phoneNumber: formData.get("phoneNumber"),
    password: formData.get("password"),
    confirmPassword: formData.get("confirm-password"),
    role: formData.get("role"),
  });

  if (!parsed.success) {
    return {
      errors: z.flattenError(parsed.error).fieldErrors,
      message: "Check the highlighted fields.",
    };
  }

  try {
    await sendAuthRequest({
      operation: "register",
      credentials: parsed.data,
    });
  } catch (error) {
    return { message: authErrorMessage(error) };
  }

  const returnTo = formData.get("returnTo");
  if (typeof returnTo === "string" && returnTo) {
    const role = parsed.data.role === 0 ? Role.Manager : Role.Tenant;
    const query = new URLSearchParams({
      returnTo: safeReturnTo(returnTo, role),
    });
    redirect(`/login?${query.toString()}`);
  }

  redirect("/login");
}

export async function logout(): Promise<{ error: string } | null> {
  try {
    await destroySession();
    return null;
  } catch (error) {
    return {
      error: `The logout was not confirmed: ${authErrorMessage(error)}`,
    };
  }
}
