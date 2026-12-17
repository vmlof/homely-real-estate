import type { Ref } from "react";
import { cn } from "cn";
import { PhoneNumberInput } from "@/components/phone-number-input";
import { CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import type { SettingsFormData } from "../schema";
import settings from "./settings.module.css";

interface PersonalFieldsProps {
  values: SettingsFormData;
  nameRef: Ref<HTMLInputElement>;
  isEditing: boolean;
  isBusy: boolean;
  onFieldChange: (field: keyof SettingsFormData, value: string) => void;
}

export default function SettingsPersonalFields({
  values,
  nameRef,
  isEditing,
  isBusy,
  onFieldChange,
}: PersonalFieldsProps) {
  return (
    <CardContent className={cn("space-y-5 px-5 py-5", settings.panelBody)}>
      <div className="space-y-2">
        <Label htmlFor="settings-name">Full name</Label>
        <Input
          ref={nameRef}
          id="settings-name"
          name="name"
          autoComplete="name"
          value={values.name}
          readOnly={!isEditing}
          disabled={isBusy}
          className="read-only:bg-muted/45 h-10"
          onChange={(event) => onFieldChange("name", event.target.value)}
        />
      </div>

      <div className={cn("grid gap-5 @md:grid-cols-2", settings.contactFields)}>
        <div className="space-y-2">
          <Label htmlFor="settings-email">Email address</Label>
          <Input
            id="settings-email"
            name="email"
            type="email"
            autoComplete="email"
            value={values.email}
            readOnly={!isEditing}
            disabled={isBusy}
            className="read-only:bg-muted/45 h-10"
            onChange={(event) => onFieldChange("email", event.target.value)}
          />
        </div>

        <div
          className={
            isEditing
              ? "space-y-2 [&_.phone-number-input]:min-h-10!"
              : "[&_.phone-number-input]:bg-muted/45! space-y-2 [&_.phone-number-input]:min-h-10!"
          }
        >
          <Label htmlFor="settings-phone">Phone number</Label>
          <PhoneNumberInput
            id="settings-phone"
            value={values.phoneNumber}
            readOnly={!isEditing || isBusy}
            onChange={(phoneNumber) =>
              onFieldChange("phoneNumber", phoneNumber ?? "")
            }
          />
        </div>
      </div>
    </CardContent>
  );
}
