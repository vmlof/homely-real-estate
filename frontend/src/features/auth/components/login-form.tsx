"use client";

import { useActionState } from "react";
import { Button } from "@/components/ui/button";
import {
  Field,
  FieldError,
  FieldGroup,
  FieldLabel,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { login, type AuthActionState } from "@/features/auth/actions";
import { AuthPasswordField } from "./auth-password-field";
import styles from "./auth.module.css";

const initialState: AuthActionState = { message: null, errors: {} };

export function LoginForm({ returnTo }: { returnTo?: string }) {
  const [state, formAction, isPending] = useActionState(login, initialState);
  const emailErrors = state.errors?.email;

  return (
    <form action={formAction}>
      <input type="hidden" name="returnTo" value={returnTo ?? ""} />
      <FieldGroup className={styles.fields}>
        <Field className={styles.field}>
          <FieldLabel htmlFor="email">Email address</FieldLabel>
          <Input
            className={styles.input}
            id="email"
            type="email"
            name="email"
            autoComplete="username"
            placeholder="you@example.com"
            aria-invalid={!!emailErrors?.length}
            aria-describedby={emailErrors?.length ? "email-error" : undefined}
          />
          <FieldError
            id="email-error"
            errors={emailErrors?.map((message) => ({ message }))}
          />
        </Field>
        <AuthPasswordField
          id="password"
          label="Password"
          autoComplete="current-password"
          errors={state.errors?.password}
        />
      </FieldGroup>
      {state.message && (
        <p role="alert" className={styles.formError}>
          {state.message}
        </p>
      )}
      <Button type="submit" disabled={isPending} className={styles.submit}>
        {isPending ? "Logging in…" : "Log in to Homely"}
      </Button>
    </form>
  );
}
