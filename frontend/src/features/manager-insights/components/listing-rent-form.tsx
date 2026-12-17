"use client";

import { useState, type SubmitEvent } from "react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import type { SessionUser } from "@/lib/auth/auth-types";
import { useUpdatePropertyPriceMutation } from "../mutations";
import { type ListingHealthItem, updatePriceSchema } from "../types";

interface ListingRentFormProps {
  listing: Pick<
    ListingHealthItem,
    "propertyId" | "pricePerMonth" | "pricePositioning"
  >;
  user: SessionUser;
}

export default function ListingRentForm({
  listing,
  user,
}: ListingRentFormProps) {
  const { propertyId, pricePerMonth, pricePositioning } = listing;
  const price = useUpdatePropertyPriceMutation(propertyId, user);
  const [draft, setDraft] = useState<string | null>(null);
  const [validationMessage, setValidationMessage] = useState<string | null>(
    null,
  );
  const inputId = `listing-rent-${propertyId}`;
  const inputErrorId = `${inputId}-error`;
  const suggestedRent = Math.max(0.01, Math.round(pricePerMonth * 95) / 100);
  const value = draft ?? String(pricePerMonth);

  function changeRent(next: string) {
    setDraft(next);
    setValidationMessage(null);
  }

  function submit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    if (price.isPending) return;

    const parsed = updatePriceSchema.safeParse({
      pricePerMonth: Number(value),
    });
    if (!parsed.success) {
      setValidationMessage(
        "Enter a positive rent with up to two decimal places.",
      );
      return;
    }
    if (parsed.data.pricePerMonth === pricePerMonth) return;
    price.mutate(parsed.data, {
      onSuccess: () => {
        setDraft(null);
        setValidationMessage(null);
      },
    });
  }

  return (
    <form
      onSubmit={submit}
      noValidate
      className="border-border grid gap-2 border-t pt-4"
    >
      <label htmlFor={inputId} className="text-sm font-semibold">
        Monthly rent (USD)
      </label>
      <div className="flex flex-wrap items-center gap-2">
        <Input
          id={inputId}
          type="number"
          inputMode="decimal"
          min="0.01"
          step="0.01"
          required
          value={value}
          onChange={(event) => changeRent(event.target.value)}
          disabled={price.isPending}
          aria-invalid={Boolean(validationMessage)}
          aria-describedby={validationMessage ? inputErrorId : undefined}
          className="min-w-24 flex-1 rounded-sm"
        />
        {pricePositioning === "AboveMarket" && (
          <Button
            type="button"
            variant="outline"
            className="rounded-sm"
            disabled={price.isPending || suggestedRent >= pricePerMonth}
            aria-label="Suggest a 5% rent reduction"
            onClick={() => changeRent(suggestedRent.toFixed(2))}
          >
            −5%
          </Button>
        )}
        <Button
          type="submit"
          className="rounded-sm"
          disabled={price.isPending || Number(value) === pricePerMonth}
        >
          {price.isPending ? "Updating…" : "Update price"}
        </Button>
      </div>
      {validationMessage && (
        <p id={inputErrorId} role="alert" className="text-destructive text-xs">
          {validationMessage}
        </p>
      )}
    </form>
  );
}
