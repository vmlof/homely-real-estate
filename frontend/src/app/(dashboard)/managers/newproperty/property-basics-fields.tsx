import { CustomFormField } from "@/components/FormField";
import styles from "../manager.module.css";

export default function PropertyBasicsFields() {
  return (
    <>
      <CustomFormField
        name="name"
        label="Property name"
        placeholder="e.g. The Olive House"
      />
      <CustomFormField
        name="description"
        label="Description"
        type="textarea"
        placeholder="Describe the home, its features and the neighborhood."
      />
      <div className={`${styles.fieldRow} ${styles.threeFields}`}>
        <CustomFormField
          name="pricePerMonth"
          label="Reference monthly rent"
          type="number"
          className={styles.moneyField}
        />
        <CustomFormField
          name="securityDeposit"
          label="Security deposit"
          type="number"
          className={styles.moneyField}
        />
        <CustomFormField
          name="applicationFee"
          label="Application fee"
          type="number"
          className={styles.moneyField}
        />
      </div>
      <fieldset className="min-w-0" aria-describedby="lease-offers-hint">
        <legend className="mb-2 text-sm font-semibold">Fixed-term lease offers</legend>
        <p id="lease-offers-hint" className="mb-4 text-sm text-muted-foreground">
          Enter a monthly rent for each term you want to offer. Leave a field blank to omit that term.
        </p>
        <div className={`${styles.fieldRow} ${styles.leaseOfferFields}`}>
          <CustomFormField name="twelveMonthRent" label="12-month lease rent" type="number" />
          <CustomFormField name="sixMonthRent" label="6-month lease rent" type="number" />
        </div>
      </fieldset>
    </>
  );
}
