import {
  alertFrequencies,
  frequencyLabels,
  type AlertCriteria,
} from "../alert-preferences";

interface AlertFrequencyProps {
  name: string;
  value: AlertCriteria["frequency"];
  onChange?: (value: AlertCriteria["frequency"]) => void;
  disabled?: boolean;
}

export default function AlertFrequency({
  name,
  value,
  onChange,
  disabled,
}: AlertFrequencyProps) {
  return (
    <fieldset className="min-w-0 disabled:opacity-60" disabled={disabled}>
      <legend className="mb-2 text-sm font-semibold">Frequency</legend>
      <div className="bg-muted/60 border-border inline-flex max-w-full flex-wrap gap-1 rounded-xl border p-1">
        {alertFrequencies.map((frequency) => (
          <label key={frequency} className="relative">
            <input
              type="radio"
              name={name}
              value={frequency}
              checked={onChange ? value === frequency : undefined}
              defaultChecked={onChange ? undefined : value === frequency}
              onChange={onChange ? () => onChange(frequency) : undefined}
              className="peer sr-only"
            />
            <span className="text-muted-foreground hover:text-foreground peer-checked:bg-primary peer-checked:text-primary-foreground peer-focus-visible:ring-ring inline-flex min-h-8 cursor-pointer items-center rounded-lg px-2.5 text-sm peer-focus-visible:ring-2">
              {frequencyLabels[frequency]}
            </span>
          </label>
        ))}
      </div>
    </fieldset>
  );
}
