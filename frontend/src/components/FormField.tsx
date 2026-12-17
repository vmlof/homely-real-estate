import React from "react";
import {
  ControllerRenderProps,
  FieldValues,
  useFormContext,
} from "react-hook-form";
import {
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { Switch } from "@/components/ui/switch";
import FormSelectControl from "./form-select-control";

interface FormFieldProps {
  name: string;
  label: string;
  type?:
    "text" | "email" | "textarea" | "number" | "select" | "switch" | "date";
  placeholder?: string;
  autoComplete?: string;
  options?: { value: string; label: string }[];
  className?: string;
}

export const CustomFormField: React.FC<FormFieldProps> = ({
  name,
  label,
  type = "text",
  placeholder,
  autoComplete,
  options,
  className,
}) => {
  const { control } = useFormContext();
  const controlId = React.useId();

  const renderFormControl = (
    field: ControllerRenderProps<FieldValues, string>,
    invalid: boolean,
  ) => {
    const controlProps = {
      id: controlId,
      "aria-invalid": invalid || undefined,
      "aria-describedby": invalid ? `${controlId}-error` : undefined,
    };

    switch (type) {
      case "textarea":
        return (
          <Textarea
            placeholder={placeholder}
            {...field}
            {...controlProps}
            rows={3}
            className="border-gray-200 p-4"
          />
        );
      case "select":
        return (
          <FormSelectControl
            value={field.value ?? null}
            onChange={field.onChange}
            onBlur={field.onBlur}
            triggerRef={field.ref}
            controlProps={controlProps}
            options={options}
            placeholder={placeholder}
          />
        );
      case "switch":
        return (
          <div className="flex items-center gap-2">
            <Switch
              checked={field.value}
              onCheckedChange={field.onChange}
              {...controlProps}
              onBlur={field.onBlur}
              ref={field.ref}
              className="text-customgreys-dirtyGrey"
            />
            <FormLabel htmlFor={controlId}>{label}</FormLabel>
          </div>
        );
      case "number":
        return (
          <Input
            type="number"
            placeholder={placeholder}
            {...field}
            {...controlProps}
            className="border-gray-200 p-4"
          />
        );
      default:
        return (
          <Input
            type={type}
            placeholder={placeholder}
            {...field}
            {...controlProps}
            autoComplete={autoComplete}
            className="border-gray-200 p-4"
          />
        );
    }
  };

  return (
    <FormField
      control={control}
      name={name}
      render={({ field, fieldState }) => (
        <FormItem
          className={`${type !== "switch" ? "rounded-md" : ""}relative ${className ?? ""}`}
        >
          {type !== "switch" && (
            <div className="flex items-center justify-between">
              <FormLabel htmlFor={controlId} className="text-sm">
                {label}
              </FormLabel>
            </div>
          )}
          <FormControl>
            {renderFormControl(field, fieldState.invalid)}
          </FormControl>
          <FormMessage id={`${controlId}-error`} className="text-destructive" />
        </FormItem>
      )}
    />
  );
};
