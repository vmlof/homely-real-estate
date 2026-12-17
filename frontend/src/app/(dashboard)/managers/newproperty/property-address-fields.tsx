import { CustomFormField } from "@/components/FormField";
import styles from "../manager.module.css";

export default function PropertyAddressFields() {
  return (
    <>
      <CustomFormField
        name="address"
        label="Street address"
        placeholder="Street and number"
        autoComplete="street-address"
      />
      <div className={styles.fieldRow}>
        <CustomFormField
          name="city"
          label="City"
          autoComplete="address-level2"
        />
        <CustomFormField
          name="state"
          label="State or province"
          autoComplete="address-level1"
        />
        <CustomFormField
          name="postalCode"
          label="Postal code"
          autoComplete="postal-code"
        />
        <CustomFormField
          name="country"
          label="Country"
          autoComplete="country-name"
        />
      </div>
      <p className="text-muted-foreground text-xs">
        Address data ©{" "}
        <a href="https://www.openstreetmap.org/copyright" className="underline">
          OpenStreetMap contributors
        </a>
      </p>
    </>
  );
}
