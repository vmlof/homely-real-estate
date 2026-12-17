import { useId, useRef, useState } from "react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import AlertFrequency from "./alert-frequency";
import {
  propertyAlertCriteria,
  type AlertCriteria,
} from "../alert-preferences";

interface AlertEditorProps {
  email: string;
  onSave: (criteria: AlertCriteria) => boolean | Promise<boolean>;
}

type AlerError = {
  field?: string;
  message: string;
};

export default function AlertEditor({ email, onSave }: AlertEditorProps) {
  const baseId = useId();
  const [error, setError] = useState<AlerError | undefined>(undefined);
  const submitting = useRef(false);
  const [pending, setPending] = useState(false);

  async function submit(event: React.SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    if (submitting.current) return;

    const form = event.currentTarget;
    const data = new FormData(form);
    const maxRent = String(data.get("maxRent") ?? "").trim();

    const parsed = propertyAlertCriteria.safeParse({
      city: data.get("city"),
      maxRent: maxRent === "" ? null : Number(maxRent),
      minimumBedrooms: Number(data.get("minimumBedrooms")),
      petsAllowed: data.has("petsAllowed"),
      parkingIncluded: data.has("parkingIncluded"),
      frequency: data.get("frequency"),
    });

    if (!parsed.success) {
      const issue = parsed.error.issues[0];

      const field = String(issue.path[0]);
      setError({ field, message: issue.message });
      form.querySelector<HTMLElement>(`[name="${field}"]`)?.focus();

      return;
    }

    if (parsed.data.maxRent === null || parsed.data.maxRent <= 0) {
      setError({
        field: "maxRent",
        message: "Enter a maximum monthly rent greater than zero.",
      });
      form.querySelector<HTMLElement>('[name="maxRent"]')?.focus();
      return;
    }
    if (parsed.data.minimumBedrooms < 1) {
      setError({
        field: "minimumBedrooms",
        message: "Choose at least one bedroom.",
      });
      form.querySelector<HTMLElement>('[name="minimumBedrooms"]')?.focus();
      return;
    }

    setError(undefined);
    submitting.current = true;
    setPending(true);
    try {
      if (await onSave(parsed.data)) form.reset();
    } catch {
      setError({ message: "Unable to save this alert. Please try again." });
    } finally {
      submitting.current = false;
      setPending(false);
    }
  }

  const inputClass = "bg-background h-10";
  const checkboxClass =
    "accent-primary focus-visible:outline-ring size-4 shrink-0 focus-visible:outline-2 focus-visible:outline-offset-2";

  return (
    <>
      <h2
        id="alert-editor-title"
        className="font-(family-name:--dashboard-serif) text-2xl font-normal"
      >
        New alert
      </h2>
      <form
        noValidate
        onSubmit={submit}
        className="mt-5 grid gap-4 text-sm"
        aria-labelledby="alert-editor-title"
      >
        <div className="grid gap-1.5">
          <label htmlFor={`${baseId}-city`} className="font-semibold">
            Region
          </label>
          <Input
            id={`${baseId}-city`}
            name="city"
            placeholder="e.g. Pasadena"
            maxLength={100}
            required
            className={inputClass}
            aria-invalid={error?.field === "city" || undefined}
          />
        </div>
        <div className="grid gap-1.5">
          <label htmlFor={`${baseId}-rent`} className="font-semibold">
            Maximum monthly rent (USD)
          </label>
          <Input
            id={`${baseId}-rent`}
            name="maxRent"
            type="number"
            inputMode="numeric"
            min={1}
            step={1}
            placeholder="e.g. 2500"
            required
            className={inputClass}
            aria-invalid={error?.field === "maxRent" || undefined}
          />
        </div>
        <div className="grid gap-1.5">
          <label htmlFor={`${baseId}-bedrooms`} className="font-semibold">
            Minimum bedrooms
          </label>
          <select
            id={`${baseId}-bedrooms`}
            name="minimumBedrooms"
            defaultValue={0}
            aria-invalid={error?.field === "minimumBedrooms" || undefined}
            className="bg-background border-input focus-visible:ring-ring h-10 w-full rounded-lg border px-2.5 outline-none focus-visible:ring-2"
          >
            <option value="0" disabled>
              Select minimum bedrooms
            </option>
            <option value="1">1 or more</option>
            <option value="2">2 or more</option>
            <option value="3">3 or more</option>
          </select>
        </div>

        <fieldset className="grid gap-2">
          <legend className="mb-2 font-semibold">Property requirements</legend>
          <label className="flex min-h-8 cursor-pointer items-center gap-2.5">
            <input
              type="checkbox"
              name="petsAllowed"
              className={checkboxClass}
            />
            Pets allowed
          </label>
          <label className="flex min-h-8 cursor-pointer items-center gap-2.5">
            <input
              type="checkbox"
              name="parkingIncluded"
              className={checkboxClass}
            />
            Parking included
          </label>
        </fieldset>

        <AlertFrequency name="frequency" value="daily" />

        <div className="grid gap-1.5">
          <label htmlFor={`${baseId}-email`} className="font-semibold">
            Account email
          </label>
          <Input
            id={`${baseId}-email`}
            type="email"
            value={email}
            readOnly
            className={`${inputClass} text-muted-foreground`}
          />
        </div>

        {error && (
          <p role="alert" className="text-destructive">
            {error.message}
          </p>
        )}

        <div className="flex flex-wrap gap-2">
          <Button
            type="submit"
            size="lg"
            disabled={pending}
            className="flex-1 rounded-full"
          >
            {pending ? "Saving…" : "Create alert"}
          </Button>
        </div>
      </form>
    </>
  );
}
