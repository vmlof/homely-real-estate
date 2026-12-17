import {
  InputGroup,
  InputGroupAddon,
  InputGroupText,
  InputGroupInput,
} from "@/components/ui/input-group";
import { LucideIcon } from "lucide-react";
import { useId } from "react";

interface MoneyFields {
  label: string;
  Icon: LucideIcon;
  value: string;
  invalid?: boolean;
  onChange?: (value: string) => void;
}

export default function MoneyFields({
  label,
  Icon,
  value,
  invalid,
  onChange,
}: MoneyFields) {
  const id = useId();

  return (
    <div className="grid min-w-0 gap-1.5">
      <label
        htmlFor={id}
        className="flex items-center gap-1.5 text-sm font-semibold"
      >
        <Icon className="text-primary size-4 shrink-0" aria-hidden="true" />
        {label}
      </label>

      <InputGroup className="bg-background h-10">
        <InputGroupAddon aria-hidden="true">
          <InputGroupText>$</InputGroupText>
        </InputGroupAddon>
        <InputGroupInput
          id={id}
          type="text"
          inputMode="decimal"
          autoComplete="off"
          maxLength={20}
          value={value}
          readOnly={!onChange}
          onChange={onChange && ((event) => onChange(event.target.value))}
          aria-invalid={invalid || undefined}
          aria-describedby={invalid ? `${id}-error` : undefined}
          className="tabular-nums"
        />
      </InputGroup>
      {invalid && (
        <p id={`${id}-error`} className="text-destructive text-xs">
          Enter an amount from $0 to $999,999,999.99.
        </p>
      )}
    </div>
  );
}
