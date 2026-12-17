"use client";

import { LockKeyhole } from "lucide-react";
import { useState } from "react";
import { cn } from "cn";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import styles from "@/app/(dashboard)/dashboard.module.css";
import settings from "./settings.module.css";
import type { UpdateSettingsInput } from "../schema";

interface PasswordFieldProps {
  id: string;
  name: keyof Pick<
    UpdateSettingsInput,
    "currentPassword" | "newPassword" | "confirmPassword"
  >;
  formId: string;
  label: string;
  placeholder: string;
  disabled: boolean;
  managerLayout: boolean;
}

function PasswordField({
  id,
  name,
  formId,
  label,
  placeholder,
  disabled,
  managerLayout,
}: PasswordFieldProps) {
  const [visible, setVisible] = useState(false);
  const showPassword = visible && !disabled;

  return (
    <div className="space-y-2">
      <Label htmlFor={id}>{label}</Label>
      <div className={managerLayout ? settings.passwordInput : undefined}>
        <Input
          id={id}
          name={name}
          form={formId}
          type={showPassword ? "text" : "password"}
          autoComplete={
            name === "currentPassword" ? "current-password" : "new-password"
          }
          className="h-9"
          placeholder={managerLayout ? placeholder : undefined}
          disabled={disabled}
        />
        {managerLayout && (
          <button
            type="button"
            disabled={disabled}
            className={settings.showPassword}
            aria-controls={id}
            aria-label={`${showPassword ? "Hide" : "Show"} ${label.toLowerCase()}`}
            onClick={() => setVisible((value) => !value)}
          >
            {showPassword ? "Hide" : "Show"}
          </button>
        )}
      </div>
    </div>
  );
}

interface PasswordPreviewProps {
  formId: string;
  disabled: boolean;
  managerLayout: boolean;
}

export function PasswordPreview({
  formId,
  disabled,
  managerLayout,
}: PasswordPreviewProps) {
  return (
    <Card className="gap-0 py-0">
      <div
        className={cn(
          "flex items-center gap-3 border-b px-5 py-4",
          settings.panelHeading,
        )}
      >
        <span className={cn(styles.panelIcon, settings.icon)}>
          <LockKeyhole className="size-4" aria-hidden="true" />
        </span>
        <h2 className="text-base font-semibold">Password</h2>
      </div>
      <div className={cn("space-y-4 p-5", settings.panelBody)}>
        <div className={managerLayout ? settings.passwordFields : "space-y-4"}>
          <PasswordField
            id={`${formId}-current-password`}
            name="currentPassword"
            formId={formId}
            label="Current password"
            placeholder="Enter your current password"
            disabled={disabled}
            managerLayout={managerLayout}
          />
          <PasswordField
            id={`${formId}-new-password`}
            name="newPassword"
            formId={formId}
            label="New password"
            placeholder="At least 8 characters"
            disabled={disabled}
            managerLayout={managerLayout}
          />
          <PasswordField
            id={`${formId}-confirm-password`}
            name="confirmPassword"
            formId={formId}
            label="Confirm new password"
            placeholder="Re-enter your new password"
            disabled={disabled}
            managerLayout={managerLayout}
          />
        </div>
        {managerLayout && (
          <div className={settings.passwordActions}>
            <Button
              type="submit"
              form={formId}
              disabled={disabled}
              aria-describedby="manager-password-help"
            >
              Update password
            </Button>
          </div>
        )}
      </div>
    </Card>
  );
}
