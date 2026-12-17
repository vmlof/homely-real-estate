"use client";

import { useActionState, useState } from "react";
import { PhoneNumberInput } from "@/components/phone-number-input";
import { Button } from "@/components/ui/button";
import {
  Field,
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { register, type AuthActionState } from "@/features/auth/actions";
import { AuthPasswordField } from "./auth-password-field";
import SignupAccountType from "./signup-account-type";
import styles from "./auth.module.css";

const initialState: AuthActionState = { message: null, errors: {} };

export function SignupForm({ returnTo }: { returnTo?: string }) {
  const [state, formAction, isPending] = useActionState(register, initialState);
  const [phoneNumber, setPhoneNumber] = useState<string | undefined>();
  const {
    username,
    email,
    phoneNumber: phoneErrors,
    password,
    confirmPassword,
    role,
  } = state.errors ?? {};

  return (
    <form action={formAction}>
      <input type="hidden" name="returnTo" value={returnTo ?? ""} />
      <FieldGroup className={styles.fields}>
        <Field className={styles.field}>
          <FieldLabel htmlFor="username">Username</FieldLabel>
          <Input
            className={styles.input}
            id="username"
            name="username"
            type="text"
            autoComplete="username"
            placeholder="Your username"
            aria-invalid={!!username?.length}
            aria-describedby={username?.length ? "username-error" : undefined}
            required
          />
          <FieldError
            id="username-error"
            errors={username?.map((message) => ({ message }))}
          />
        </Field>

        <Field className={styles.field}>
          <FieldLabel htmlFor="email">Email address</FieldLabel>
          <Input
            className={styles.input}
            id="email"
            name="email"
            type="email"
            autoComplete="email"
            placeholder="you@example.com"
            aria-invalid={!!email?.length}
            aria-describedby={email?.length ? "email-error" : undefined}
            required
          />
          <FieldError
            id="email-error"
            errors={email?.map((message) => ({ message }))}
          />
        </Field>

        <Field className={styles.field}>
          <FieldLabel htmlFor="phone">Phone number</FieldLabel>
          <PhoneNumberInput
            id="phone"
            value={phoneNumber}
            onChange={setPhoneNumber}
            aria-invalid={!!phoneErrors?.length}
            aria-describedby={phoneErrors?.length ? "phone-error" : undefined}
            required
          />
          <input type="hidden" name="phoneNumber" value={phoneNumber ?? ""} />
          <FieldError
            id="phone-error"
            errors={phoneErrors?.map((message) => ({ message }))}
          />
        </Field>

        <AuthPasswordField
          id="password"
          label="Password"
          autoComplete="new-password"
          errors={password}
          required
        />

        <AuthPasswordField
          id="confirm-password"
          label="Confirm password"
          autoComplete="new-password"
          errors={confirmPassword}
          required
        />

        <SignupAccountType errors={role} />
      </FieldGroup>

      {state.message && (
        <p role="alert" className={styles.formError}>
          {state.message}
        </p>
      )}
      <Button type="submit" disabled={isPending} className={styles.submit}>
        {isPending ? "Creating account…" : "Create your account"}
      </Button>
    </form>
  );
}
