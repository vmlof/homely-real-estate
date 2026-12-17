import { Droplet, FileText, Flame, Wifi, Zap } from "lucide-react";
import favorites from "@/app/(dashboard)/tenants/favorites/favorites.module.css";
import MoneyFields from "@/features/expenses/components/money-fields";
import {
  calculateExpenses,
  expenseDefaults,
  type ExpenseInputs,
} from "@/features/expenses/expense-estimate";
import styles from "./favorites-comparison.module.css";

const expenseFields = [
  { name: "electricity", label: "Electricity", Icon: Zap },
  { name: "water", label: "Water", Icon: Droplet },
  { name: "gas", label: "Gas", Icon: Flame },
  { name: "internet", label: "Internet", Icon: Wifi },
  { name: "fees", label: "Building fees", Icon: FileText },
] as const;

const exampleExpenses: ExpenseInputs = {
  ...expenseDefaults,
  electricity: "85",
  water: "45",
  internet: "60",
  fees: "20",
};

interface CompareExpenseEstimatorProps {
  inputs: ExpenseInputs;
  onChange: (inputs: ExpenseInputs) => void;
}

export default function CompareExpenseEstimator({
  inputs,
  onChange,
}: CompareExpenseEstimatorProps) {
  const { invalidFields } = calculateExpenses(0, inputs);

  return (
    <section
      className={styles.estimator}
      aria-labelledby="compare-estimator-title"
    >
      <div className={styles.estimatorHeader}>
        <div>
          <h2 id="compare-estimator-title">Adjust monthly expense estimates</h2>
          <p>Enter the monthly fees and utilities you expect to pay.</p>
        </div>
        <div className={styles.presets}>
          <button
            type="button"
            className={favorites.secondary}
            onClick={() => onChange(exampleExpenses)}
          >
            Use $210 example
          </button>
          <button
            type="button"
            className={favorites.secondary}
            onClick={() => onChange(expenseDefaults)}
          >
            Reset to $0
          </button>
        </div>
      </div>
      <div className={styles.expenseFields}>
        {expenseFields.map(({ name, label, Icon }) => (
          <MoneyFields
            key={name}
            label={label}
            Icon={Icon}
            value={inputs[name]}
            invalid={invalidFields.includes(name)}
            onChange={(value) => onChange({ ...inputs, [name]: value })}
          />
        ))}
      </div>
    </section>
  );
}
