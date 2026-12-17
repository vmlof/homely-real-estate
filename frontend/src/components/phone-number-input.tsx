"use client";

import type { ComponentPropsWithRef } from "react";
import PhoneInput from "react-phone-number-input";
import "react-phone-number-input/style.css";

type PhoneNumberInputProps = {
  id: string;
  value: string | undefined;
  onChange: (value: string | undefined) => void;
  onBlur?: () => void;
  inputRef?: ComponentPropsWithRef<typeof PhoneInput>["ref"];
  readOnly?: boolean;
  required?: boolean;
  "aria-invalid"?: boolean;
  "aria-describedby"?: string;
};

export function PhoneNumberInput({
  id,
  value,
  onChange,
  onBlur,
  inputRef,
  readOnly,
  required,
  "aria-invalid": ariaInvalid,
  "aria-describedby": ariaDescribedBy,
}: PhoneNumberInputProps) {
  return (
    <PhoneInput
      ref={inputRef}
      id={id}
      defaultCountry="US"
      limitMaxLength
      addInternationalOption={false}
      value={value}
      onChange={onChange}
      onBlur={onBlur}
      placeholder="+1 99999-9999"
      className="phone-number-input"
      autoComplete="tel"
      readOnly={readOnly}
      required={required}
      aria-invalid={ariaInvalid}
      aria-describedby={ariaDescribedBy}
    />
  );
}
