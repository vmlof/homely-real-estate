import { Slider } from "@/components/ui/slider";
import styles from "@/app/(nondashboard)/search/search-page.module.css";

interface RangeSliderProps {
  title: string;
  range: readonly [number | null, number | null];
  max: number;
  formatValue: (value: number) => string;
  onRangeChange: (range: [number, number]) => void;
}

export default function FilterRangeSlider({
  title,
  range,
  max,
  formatValue,
  onRangeChange,
}: RangeSliderProps) {
  const [lower, upper] = range;
  const minValue = lower ?? 0;
  const maxValue = upper ?? max;

  return (
    <fieldset>
      <legend>{title}</legend>
      <Slider
        min={0}
        max={max}
        step={100}
        value={[minValue, maxValue]}
        getAriaLabel={(index) =>
          `${index === 0 ? "Minimum" : "Maximum"} ${title.toLowerCase()}`
        }
        getAriaValueText={(_, value, index) =>
          formatValue(value ?? (index === 0 ? minValue : maxValue))
        }
        onValueChange={(value) => onRangeChange(value as [number, number])}
        className={styles.slider}
      />
      <div className={styles.rangeValues}>
        <span>{formatValue(minValue)}</span>
        <span>{formatValue(maxValue)}</span>
      </div>
    </fieldset>
  );
}
