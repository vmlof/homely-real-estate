"use client";

import { Combobox } from "@base-ui/react/combobox";
import { CheckIcon, ChevronDownIcon, XIcon } from "lucide-react";
import { useId, useMemo } from "react";
import { useFormContext } from "react-hook-form";
import type { z } from "zod";
import {
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import type { createPropertyFormSchema } from "@/features/properties/schema";

type PropertyFormInput = z.input<typeof createPropertyFormSchema>;
type Category = "amenities" | "highlights";

type Option = {
  value: PropertyFormInput[Category][number];
  label: string;
};

type Props = {
  name: Category;
  label: string;
  placeholder: string;
  options: readonly Option[];
};

export function PropertyMultiSelectField({
  name,
  label,
  placeholder,
  options,
}: Props) {
  const { control } = useFormContext<PropertyFormInput>();
  const inputId = useId();
  const errorId = `${inputId}-error`;
  const items = useMemo(
    () =>
      Combobox.createItems(options, {
        getValue: (option) => option.value,
        getLabel: (option) => option.label,
      }),
    [options],
  );

  return (
    <FormField
      control={control}
      name={name}
      render={({ field, fieldState }) => (
        <FormItem className="min-w-0">
          <FormLabel htmlFor={inputId}>{label}</FormLabel>
          <Combobox.Root
            multiple
            items={items}
            value={field.value}
            onValueChange={field.onChange}
          >
            <Combobox.InputGroup
              data-invalid={fieldState.invalid || undefined}
              className="border-input bg-background focus-within:border-ring focus-within:ring-ring/40 data-invalid:border-destructive flex min-h-10 min-w-0 items-center gap-1 rounded-sm border px-2 focus-within:ring-2"
            >
              <Combobox.Chips
                aria-label={`Selected ${label.toLowerCase()}`}
                className="flex min-w-0 flex-1 flex-wrap items-center gap-1 py-1"
              >
                {field.value.map((value) => {
                  const text =
                    options.find((option) => option.value === value)?.label ??
                    value;

                  return (
                    <Combobox.Chip
                      key={value}
                      aria-label={text}
                      aria-description="Delete or Backspace removes this item."
                      className="bg-muted text-foreground focus-visible:outline-ring inline-flex max-w-full items-center gap-1 rounded py-0.5 pr-1 pl-2 text-xs focus-visible:outline-2"
                    >
                      <span className="min-w-0 wrap-break-word">{text}</span>
                      <Combobox.ChipRemove
                        type="button"
                        aria-label={`Remove ${text}`}
                        className="text-muted-foreground hover:bg-background hover:text-foreground grid size-5 shrink-0 cursor-pointer place-items-center rounded"
                      >
                        <XIcon className="size-3" aria-hidden="true" />
                      </Combobox.ChipRemove>
                    </Combobox.Chip>
                  );
                })}
                <Combobox.Input
                  id={inputId}
                  ref={field.ref}
                  onBlur={field.onBlur}
                  placeholder={field.value.length ? undefined : placeholder}
                  aria-invalid={fieldState.invalid || undefined}
                  aria-describedby={fieldState.invalid ? errorId : undefined}
                  aria-description={
                    field.value.length
                      ? "At the start of the search field, use Left Arrow to reach selected items."
                      : undefined
                  }
                  className="placeholder:text-muted-foreground min-h-7 min-w-16 flex-1 bg-transparent px-1 text-sm outline-none"
                />
              </Combobox.Chips>
              <Combobox.Trigger
                type="button"
                aria-label={`Show ${label.toLowerCase()} options`}
                className="text-muted-foreground hover:text-foreground grid size-7 shrink-0 cursor-pointer place-items-center rounded"
              >
                <ChevronDownIcon className="size-4" aria-hidden="true" />
              </Combobox.Trigger>
            </Combobox.InputGroup>

            <Combobox.Portal>
              <Combobox.Positioner
                align="start"
                sideOffset={4}
                className="isolate z-50"
              >
                <Combobox.Popup className="bg-popover text-popover-foreground ring-foreground/10 max-h-(--available-height) w-(--anchor-width) overflow-y-auto rounded-lg text-sm shadow-md ring-1">
                  <Combobox.Empty className="text-muted-foreground px-3 py-2 empty:p-0">
                    No results found.
                  </Combobox.Empty>
                  <Combobox.List className="p-1 empty:p-0">
                    {(option: Option) => (
                      <Combobox.Item
                        key={option.value}
                        value={option.value}
                        className="data-highlighted:bg-accent data-highlighted:text-accent-foreground flex cursor-default items-center justify-between gap-2 rounded-md px-2 py-1.5"
                      >
                        {option.label}
                        <Combobox.ItemIndicator>
                          <CheckIcon className="size-4" aria-hidden="true" />
                        </Combobox.ItemIndicator>
                      </Combobox.Item>
                    )}
                  </Combobox.List>
                </Combobox.Popup>
              </Combobox.Positioner>
            </Combobox.Portal>
          </Combobox.Root>
          <FormMessage id={errorId} />
        </FormItem>
      )}
    />
  );
}
