"use client";

import { useState } from "react";
import { Field, FieldError, FieldLabel } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import styles from "./auth.module.css";

type AuthPasswordFieldProps = {
  id: "password" | "confirm-password";
  label: string;
  autoComplete: "current-password" | "new-password";
  errors?: string[];
  required?: boolean;
};

export function AuthPasswordField({
  id,
  label,
  autoComplete,
  errors,
  required,
}: AuthPasswordFieldProps) {
  const [visible, setVisible] = useState(false);
  const errorId = `${id}-error`;
  const inputName = id === "password" ? "password" : "password confirmation";

  return (
    <Field className={styles.field}>
      <FieldLabel htmlFor={id}>{label}</FieldLabel>
      <div className={styles.passwordField}>
        <Input
          className={styles.input}
          id={id}
          name={id}
          type={visible ? "text" : "password"}
          autoComplete={autoComplete}
          placeholder="••••••••"
          required={required}
          aria-invalid={!!errors?.length}
          aria-describedby={errors?.length ? errorId : undefined}
        />
        <button
          type="button"
          className={styles.passwordToggle}
          aria-controls={id}
          aria-label={`${visible ? "Hide" : "Show"} ${inputName}`}
          onClick={() => setVisible(!visible)}
        >
          {visible ? "Hide" : "Show"}
        </button>
      </div>
      <FieldError
        id={errorId}
        errors={errors?.map((message) => ({ message }))}
      />
    </Field>
  );
}
