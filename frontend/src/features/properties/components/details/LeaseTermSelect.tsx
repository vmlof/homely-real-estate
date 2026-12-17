import { ChevronDown } from "lucide-react";
import type { LeaseOffer } from "../../lease-offers";
import { rentFormat } from "./PropertyOverview";
import styles from "./listing.module.css";

interface LeaseTermSelectProps {
  offers: LeaseOffer[];
  selected?: LeaseOffer["months"];
  onChange: (months: LeaseOffer["months"]) => void;
}

export default function LeaseTermSelect({
  offers,
  selected,
  onChange,
}: LeaseTermSelectProps) {
  if (!offers.length) return null;

  return (
    <label className={styles.leaseField}>
      Lease term
      <span className={styles.selectWrap}>
        <select
          value={selected}
          onChange={(event) => {
            const offer = offers.find(
              ({ months }) => String(months) === event.target.value,
            );
            if (offer) onChange(offer.months);
          }}
        >
          {offers.map(({ months, monthlyRent }) => (
            <option value={months} key={months}>
              {months} Months — {rentFormat.format(monthlyRent)}/mo
            </option>
          ))}
        </select>
        <ChevronDown size={14} aria-hidden />
      </span>
    </label>
  );
}
