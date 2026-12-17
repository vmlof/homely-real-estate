import { Circle, CircleCheck, ShieldCheck } from "lucide-react";
import Image from "next/image";
import { useWatch, type Control } from "react-hook-form";
import type { z } from "zod";
import {
  managerHouseImage,
  managerRent,
} from "@/features/manager/presentation";
import type {
  createPropertyFormSchema,
  CreatePropertyFormData,
} from "@/features/properties/schema";
import dashboard from "../../dashboard.module.css";
import styles from "../manager.module.css";

interface Props {
  control: Control<
    z.input<typeof createPropertyFormSchema>,
    unknown,
    CreatePropertyFormData
  >;
}

export default function NewPropertyPreview({ control }: Props) {
  const [name, price, address, city, state, postalCode, country] = useWatch({
    control,
    name: [
      "name",
      "pricePerMonth",
      "address",
      "city",
      "state",
      "postalCode",
      "country",
    ],
  });
  const hasRent = Number.isFinite(Number(price)) && Number(price) > 0;
  const location = [city?.trim(), state?.trim()].filter(Boolean).join(", ");
  const checklist = [
    { label: "Add a property name", complete: Boolean(name?.trim()) },
    { label: "Set monthly rent", complete: hasRent },
    {
      label: "Enter the full address",
      complete: [address, city, state, postalCode, country].every((part) =>
        part?.trim(),
      ),
    },
  ];

  return (
    <aside
      className={styles.formAside}
      aria-label="Listing preview and checklist"
    >
      <section className={styles.panel} aria-labelledby="listing-preview">
        <Image
          src={managerHouseImage}
          alt=""
          width={480}
          height={296}
          loading="eager"
          className={styles.previewImage}
        />
        <span className={styles.previewCaption}>Example photo</span>
        <div className={styles.previewBody}>
          <h2 id="listing-preview" className="text-primary text-xs font-bold">
            Listing preview
          </h2>
          <p className={`${styles.sectionTitle} mt-2`}>
            {name?.trim() || "Your property name"}
          </p>
          <p className="text-muted-foreground mt-1 text-xs">
            {location || "City, state"}
          </p>
          <dl className={styles.previewRent}>
            <dt>Monthly rent</dt>
            <dd>{hasRent ? managerRent.format(Number(price)) : "—"}</dd>
          </dl>
        </div>
      </section>
      <section className={`${styles.panel} p-4`}>
        <h2 className={styles.panelTitle}>
          <span className={dashboard.panelIcon}>
            <ShieldCheck size={17} aria-hidden="true" />
          </span>
          Before you create
        </h2>
        <ul className={styles.checklist}>
          {checklist.map(({ label, complete }) => (
            <li key={label}>
              {complete ? (
                <CircleCheck size={15} aria-hidden="true" />
              ) : (
                <Circle size={15} aria-hidden="true" />
              )}
              <span className="sr-only">
                {complete ? "Complete. " : "To do. "}
              </span>
              {label}
            </li>
          ))}
        </ul>
      </section>
    </aside>
  );
}
