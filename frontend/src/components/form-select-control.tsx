import type { ComponentProps } from "react";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

type Props = {
  value: string | null;
  onChange: (value: string) => void;
  onBlur: () => void;
  triggerRef: ComponentProps<typeof SelectTrigger>["ref"];
  controlProps: Pick<
    ComponentProps<typeof SelectTrigger>,
    "id" | "aria-invalid" | "aria-describedby"
  >;
  options?: { value: string; label: string }[];
  placeholder?: string;
};

export default function FormSelectControl({
  value,
  onChange,
  onBlur,
  triggerRef,
  controlProps,
  options,
  placeholder,
}: Props) {
  return (
    <Select
      value={value}
      items={options}
      onValueChange={(nextValue) => onChange(nextValue ?? "")}
    >
      <SelectTrigger
        {...controlProps}
        onBlur={onBlur}
        ref={triggerRef}
        className="w-full border-gray-200 p-4"
      >
        <SelectValue placeholder={placeholder} />
      </SelectTrigger>
      <SelectContent className="w-full border-gray-200 shadow">
        {options?.map((option) => (
          <SelectItem
            key={option.value}
            value={option.value}
            className={`hover:text-customgreys-darkGrey! cursor-pointer hover:bg-gray-100!`}
          >
            {option.label}
          </SelectItem>
        ))}
      </SelectContent>
    </Select>
  );
}
