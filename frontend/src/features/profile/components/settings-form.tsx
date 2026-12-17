"use client";

import { useId, useRef, useState, type SubmitEvent } from "react";
import {
  CircleCheck,
  CircleX,
  Contact,
  LoaderCircle,
  Pencil,
} from "lucide-react";
import { cn } from "cn";
import { toast } from "sonner";
import Header from "@/components/Header";
import { Button } from "@/components/ui/button";
import { Card } from "@/components/ui/card";
import type { SessionUser } from "@/lib/auth/auth-types";
import { useUpdateSettingsMutation } from "../mutations";
import { type SettingsFormData, updateSettingsSchema } from "../schema";
import { PasswordPreview } from "./account-previews";
import SettingsAccountAside from "./settings-account-aside";
import SettingsPersonalFields from "./settings-personal-fields";
import styles from "@/app/(dashboard)/dashboard.module.css";
import settings from "./settings.module.css";

type SettingsFormProps = {
  title: string;
  accountType: string;
  managerLayout?: boolean;
  savedValues: SettingsFormData;
  user: SessionUser;
};

export function SettingsForm({
  title,
  accountType,
  managerLayout = false,
  savedValues,
  user,
}: SettingsFormProps) {
  const formId = useId();
  const nameRef = useRef<HTMLInputElement>(null);
  const mutation = useUpdateSettingsMutation(user);
  const isSaving = mutation.isPending;
  const [draft, setDraft] = useState<SettingsFormData | null>(null);
  const [error, setError] = useState<string | null>(null);
  const isEditing = draft !== null;
  const values = draft ?? savedValues;

  function startEditing() {
    setError(null);
    setDraft(savedValues);
    requestAnimationFrame(() => nameRef.current?.focus());
  }

  function cancelEditing() {
    setDraft(null);
    setError(null);
  }

  function handleFieldChange(field: keyof SettingsFormData, value: string) {
    setDraft((currentDraft) => {
      if (!currentDraft) return null;

      return {
        ...currentDraft,
        [field]: value,
      };
    });
  }

  async function saveChanges(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!draft || isSaving) return;

    const formData = new FormData(event.currentTarget);
    const parsed = updateSettingsSchema.safeParse({
      ...draft,
      currentPassword: formData.get("currentPassword") ?? undefined,
      newPassword: formData.get("newPassword") ?? undefined,
      confirmPassword: formData.get("confirmPassword") ?? undefined,
    });

    if (!parsed.success) {
      setError(parsed.error.issues[0]?.message ?? "Invalid settings.");
      return;
    }

    setError(null);

    try {
      await mutation.mutateAsync(parsed.data);
      toast.success("Settings saved.", {
        position: "bottom-right",
        icon: <CircleCheck aria-hidden="true" />,
      });
      setDraft(null);
    } catch (error) {
      const message =
        error instanceof Error
          ? error.message
          : "We could not reach the service. Please try again.";

      setError(message);
      toast.error(message, {
        position: "bottom-right",
        icon: <CircleX aria-hidden="true" />,
      });
    }
  }

  return (
    <section className={managerLayout ? settings.manager : undefined}>
      {managerLayout ? (
        <header className={settings.heading}>
          <p className={settings.workspaceLabel}>Homely for managers</p>
          <h1>{title}</h1>
          <p>Manage your profile, contact details, and password.</p>
        </header>
      ) : (
        <Header
          title={title}
          subtitle="Manage your profile and contact details."
        />
      )}

      <div
        className={cn(
          "grid items-start gap-4 xl:grid-cols-[minmax(0,1fr)_minmax(210px,.42fr)]",
          settings.grid,
        )}
      >
        <div className={cn("@container grid min-w-0 gap-5", settings.main)}>
          <Card className="min-w-0 gap-0 py-0">
            <div
              className={cn(
                "flex flex-wrap items-center justify-between gap-4 border-b px-5 py-4",
                settings.panelHeading,
              )}
            >
              <div className="flex items-center gap-3">
                <span className={cn(styles.panelIcon, settings.icon)}>
                  <Contact className="size-4" aria-hidden="true" />
                </span>
                <h2 className="text-base font-semibold">
                  Personal information
                </h2>
              </div>
              {!isEditing && (
                <Button
                  type="button"
                  variant="outline"
                  className={settings.editButton}
                  onClick={startEditing}
                  disabled={isSaving}
                >
                  <Pencil aria-hidden="true" />
                  Edit profile
                </Button>
              )}
            </div>

            <form
              id={formId}
              noValidate
              onSubmit={saveChanges}
              aria-busy={isSaving}
            >
              <SettingsPersonalFields
                values={values}
                nameRef={nameRef}
                isEditing={isEditing}
                isBusy={isSaving}
                onFieldChange={handleFieldChange}
              />

              {isEditing && (
                <div
                  className={cn(
                    "bg-muted/30 border-t px-5 py-4 sm:px-6",
                    settings.formActions,
                  )}
                >
                  {error && (
                    <p role="alert" className="text-destructive mb-3 text-sm">
                      {error}
                    </p>
                  )}
                  <div className="flex flex-wrap justify-end gap-2">
                    <Button
                      type="button"
                      variant="outline"
                      onClick={cancelEditing}
                      disabled={isSaving}
                    >
                      Cancel
                    </Button>
                    <Button type="submit" disabled={isSaving}>
                      {isSaving && (
                        <LoaderCircle
                          className="animate-spin"
                          aria-hidden="true"
                        />
                      )}
                      {isSaving ? "Saving…" : "Save changes"}
                    </Button>
                  </div>
                </div>
              )}
            </form>
          </Card>
          <PasswordPreview
            key={String(isEditing)}
            formId={formId}
            disabled={!isEditing || isSaving}
            managerLayout={managerLayout}
          />
        </div>
        <SettingsAccountAside
          accountType={accountType}
          managerLayout={managerLayout}
        />
      </div>
    </section>
  );
}
