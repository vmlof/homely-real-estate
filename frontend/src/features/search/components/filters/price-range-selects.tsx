import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { formatPriceValue } from "@/lib/utils";
import styles from "@/app/(nondashboard)/search/search-page.module.css";

const priceBounds = [
  {
    isMin: true,
    anyLabel: "No minimum",
    prices: [500, 1000, 1500, 2000, 3000, 5000, 10000],
  },
  {
    isMin: false,
    anyLabel: "No maximum",
    prices: [1000, 2000, 3000, 5000, 10000],
  },
];

interface RangeSelectsProps {
  range: readonly [number | null, number | null];
  onPriceChange: (value: string | null, isMin: boolean) => void;
}

export default function PriceRangeSelects({
  range,
  onPriceChange,
}: RangeSelectsProps) {
  return (
    <div className={styles.rooms}>
      {priceBounds.map(({ isMin, anyLabel, prices }) => {
        const value = range[isMin ? 0 : 1];
        return (
          <Select
            key={anyLabel}
            value={value?.toString() || "any"}
            onValueChange={(nextValue) => onPriceChange(nextValue, isMin)}
          >
            <SelectTrigger
              className={styles.select}
              aria-label={
                isMin ? "Minimum monthly rent" : "Maximum monthly rent"
              }
            >
              <SelectValue>
                {value === null ? anyLabel : formatPriceValue(value, isMin)}
              </SelectValue>
            </SelectTrigger>
            <SelectContent className="bg-white">
              <SelectItem value="any">{anyLabel}</SelectItem>
              {prices.map((price) => (
                <SelectItem key={price} value={price.toString()}>
                  {isMin ? `$${price / 1000}k+` : `<$${price / 1000}k`}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        );
      })}
    </div>
  );
}
