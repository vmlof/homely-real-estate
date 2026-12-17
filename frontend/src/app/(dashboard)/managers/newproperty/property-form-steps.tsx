import styles from "../manager.module.css";

const steps = [
  {
    id: "basics",
    label: "Basics",
    title: "Basic information",
    hint: "Introduce your property and set the rent and fees.",
  },
  {
    id: "details",
    label: "Property details",
    title: "Property details",
    hint: "List the rooms, features and amenities available.",
  },
  {
    id: "location",
    label: "Location",
    title: "Property address",
    hint: "Use the full address to locate the property.",
  },
  {
    id: "photos",
    label: "Photos",
    title: "Property photos",
    hint: "Bright, clear photos help people imagine being here.",
  },
  {
    id: "review",
    label: "Review",
    title: "Review and create",
    hint: "Check the listing details before creating your property.",
  },
] as const;

export const initialPropertyStep = steps[0].id;

function stepNumber(index: number) {
  return String(index + 1).padStart(2, "0");
}

type FormSectionProps = {
  index: number;
  children: React.ReactNode;
};

export function PropertyFormSection({ index, children }: FormSectionProps) {
  const { id, title, hint } = steps[index];

  return (
    <section
      id={id}
      tabIndex={-1}
      aria-labelledby={`${id}-title`}
      className={`${styles.panel} ${styles.formSection}`}
    >
      <div className={styles.panelHeader}>
        <span className={styles.step} aria-hidden="true">
          {stepNumber(index)}
        </span>
        <div>
          <h2 id={`${id}-title`}>{title}</h2>
          <p>{hint}</p>
        </div>
      </div>
      <div className={styles.fieldGrid}>{children}</div>
    </section>
  );
}

type FormProgressProps = {
  currentStep: string;
  onStepChange: (step: string) => void;
};

export function PropertyFormProgress({
  currentStep,
  onStepChange,
}: FormProgressProps) {
  return (
    <nav
      aria-label="Form sections"
      className={`${styles.panel} ${styles.progress}`}
    >
      {steps.map(({ id, label }, index) => (
        <a
          key={id}
          href={`#${id}`}
          aria-current={currentStep === id ? "step" : undefined}
          onClick={() => onStepChange(id)}
        >
          <span className={styles.step} aria-hidden="true">
            {stepNumber(index)}
          </span>
          {label}
        </a>
      ))}
    </nav>
  );
}
