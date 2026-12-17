import { CustomFormField } from "@/components/FormField";
import { AmenityEnum, HighlightEnum, PropertyTypeEnum } from "@/lib/constants";
import styles from "../manager.module.css";
import { PropertyMultiSelectField } from "./property-multi-select-field";

function listingOptions<Value extends string>(values: Value[]) {
  return values.map((value) => ({
    value,
    label:
      value === "Tinyhouse"
        ? "Tiny house"
        : value.replace(/([a-z])([A-Z])/g, "$1 $2"),
  }));
}

const propertyTypes = listingOptions(Object.values(PropertyTypeEnum));
const amenities = listingOptions(Object.values(AmenityEnum));
const highlights = listingOptions(Object.values(HighlightEnum));

export default function PropertyDetailsFields() {
  return (
    <>
      <div className={`${styles.fieldRow} ${styles.threeFields}`}>
        <CustomFormField name="beds" label="Bedrooms" type="number" />
        <CustomFormField name="baths" label="Bathrooms" type="number" />
        <CustomFormField name="squareFeet" label="Square feet" type="number" />
      </div>
      <CustomFormField
        name="propertyType"
        label="Property type"
        type="select"
        options={propertyTypes}
      />
      <div className={styles.fieldRow}>
        <CustomFormField
          name="isPetsAllowed"
          label="Pets allowed"
          type="switch"
          className={styles.switchField}
        />
        <CustomFormField
          name="isParkingIncluded"
          label="Parking included"
          type="switch"
          className={styles.switchField}
        />
      </div>
      <div className={styles.fieldRow}>
        <PropertyMultiSelectField
          name="amenities"
          label="Amenities"
          placeholder="Search amenities"
          options={amenities}
        />
        <PropertyMultiSelectField
          name="highlights"
          label="Highlights"
          placeholder="Search highlights"
          options={highlights}
        />
      </div>
    </>
  );
}
