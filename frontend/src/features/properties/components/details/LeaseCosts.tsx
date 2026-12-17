import type { Property } from "@/types";
import type { LeaseOffer } from "../../lease-offers";
import { rentFormat } from "./PropertyOverview";
import styles from "./listing.module.css";

interface LeaseCostsProps {
  property: Property;
  offer?: LeaseOffer;
  compact?: boolean;
}

export default function LeaseCosts({
  property,
  offer,
  compact,
}: LeaseCostsProps) {
  const rent = offer?.monthlyRent ?? property.pricePerMonth;
  const total = rent + property.securityDeposit + property.applicationFee;

  if (compact) {
    return (
      <dl className={styles.quote}>
        <div>
          <dt>{offer ? "Selected lease" : "Monthly rent"}</dt>
          <dd>
            {offer
              ? `${offer.months} Months (${rentFormat.format(rent)}/mo)`
              : rentFormat.format(rent)}
          </dd>
        </div>
        <div>
          <dt>Estimated initial costs</dt>
          <dd>{rentFormat.format(total)}</dd>
        </div>
      </dl>
    );
  }

  return (
    <dl className={styles.costs}>
      <div>
        <dt>
          {offer ? `Monthly rent (${offer.months} months)` : "Monthly rent"}
        </dt>
        <dd>{rentFormat.format(rent)}</dd>
      </div>
      <div>
        <dt>Security deposit</dt>
        <dd>{rentFormat.format(property.securityDeposit)}</dd>
      </div>
      <div>
        <dt>Application fee</dt>
        <dd>{rentFormat.format(property.applicationFee)}</dd>
      </div>
      <div>
        <dt>Estimated initial costs</dt>
        <dd>{rentFormat.format(total)}</dd>
      </div>
    </dl>
  );
}
