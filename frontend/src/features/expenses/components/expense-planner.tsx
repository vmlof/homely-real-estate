import { useState, useSyncExternalStore } from "react";
import { ExpenseLease } from "../schema";
import {
  calculateExpenses,
  expenseCurrency,
  expenseDefaults,
  ExpenseInputs,
  housingBenchmark,
  incomePresets,
} from "../expense-estimate";
import {
  Building2,
  CreditCard,
  Droplet,
  FileText,
  Flame,
  House,
  RotateCcw,
  Wifi,
  Zap,
} from "lucide-react";
import MoneyFields from "./money-fields";
import ExpenseSummary from "../expense-summary";
import { Button } from "@/components/ui/button";
import {
  parseSavedExpenses,
  readSavedExpenses,
  saveEstimatedExpenses,
  subscribeToSavedExpenses,
} from "../expense-storage";

const panelClass =
  "border-border bg-card shadow-(--dashboard-shadow) min-w-0 rounded-2xl border p-5 sm:p-6";
const headingClass =
  "text-muted-foreground mb-3 text-xs font-semibold tracking-wider uppercase";
const serverExpenses = () => null;

const expenseGroups = [
  {
    title: "Housing",
    showContractRent: true,
    fields: [{ name: "fees", label: "Building fees", Icon: FileText }],
  },
  {
    title: "Estimated utilities",
    showContractRent: false,
    fields: [
      { name: "water", label: "Water", Icon: Droplet },
      { name: "electricity", label: "Electricity", Icon: Zap },
      { name: "gas", label: "Gas", Icon: Flame },
      { name: "internet", label: "Internet", Icon: Wifi },
    ],
  },
] as const;

interface ExpensePlannerProps {
  lease: ExpenseLease;
  selector: React.ReactNode;
  accountId: string;
}

export default function ExpensePlanner({
  lease,
  selector,
  accountId,
}: ExpensePlannerProps) {
  const savedExpenses = useSyncExternalStore(
    subscribeToSavedExpenses,
    () => readSavedExpenses(accountId),
    serverExpenses,
  );
  const [draft, setInputs] = useState<ExpenseInputs>();
  const inputs = draft ?? parseSavedExpenses(savedExpenses);
  const { estimate, invalidFields } = calculateExpenses(
    lease.monthlyRent,
    inputs,
  );

  function changeAmount(name: keyof ExpenseInputs, value: string) {
    const next = { ...inputs, [name]: value };
    setInputs(next);
    if (
      name !== "income" &&
      calculateExpenses(0, { ...next, income: "" }).estimate
    ) {
      saveEstimatedExpenses(accountId, next);
    }
  }

  function reset() {
    setInputs(expenseDefaults);
    saveEstimatedExpenses(accountId, expenseDefaults);
  }

  return (
    <div className="mx-auto max-w-5xl">
      <header className="border-border flex flex-wrap items-end justify-between gap-x-5 gap-y-4 border-b pb-6">
        <div>
          <h1>Expenses</h1>
          <p className="text-muted-foreground mt-2 max-w-lg text-sm leading-relaxed">
            Estimate your total monthly cost of living, including rent, fees,
            and utilities.
          </p>
        </div>
        <div className="bg-card border-border flex max-w-full min-w-0 items-center gap-3 rounded-xl border px-4 py-3">
          <span className="bg-accent text-accent-foreground grid size-10 shrink-0 place-items-center rounded-lg">
            <Building2 className="size-5" aria-hidden="true" />
          </span>
          <div className="min-w-0">
            {selector ?? (
              <div>
                <p className="text-muted-foreground text-xs">Active lease</p>
                <p className="font-(family-name:--dashboard-serif) font-medium wrap-break-word">
                  {lease.propertyName}
                </p>
              </div>
            )}
          </div>
        </div>
      </header>

      <div className="mt-7 grid items-start gap-5 lg:grid-cols-[minmax(0,1.15fr)_minmax(0,1fr)]">
        <section aria-labelledby="expense-input-title" className={panelClass}>
          <div className="mb-5 flex flex-wrap items-start justify-between gap-3">
            <div>
              <h2
                id="expense-input-title"
                className="font-(family-name:--dashboard-serif) text-[25px] leading-tight"
              >
                Your costs
              </h2>
              <p className="text-muted-foreground mt-1 text-sm">
                Enter monthly amounts in USD.
              </p>
            </div>
            <Button
              type="button"
              variant="outline"
              className="rounded-full"
              onClick={reset}
            >
              <RotateCcw aria-hidden="true" />
              Reset
            </Button>
          </div>

          <div className="grid gap-5">
            {expenseGroups.map(({ title, fields, showContractRent }) => (
              <div key={title} className="border-border border-b pb-5">
                <fieldset className="min-w-0">
                  <legend className={headingClass}>{title}</legend>
                  <div className="grid grid-cols-2 gap-3">
                    {showContractRent && (
                      <MoneyFields
                        label="Contract rent"
                        Icon={House}
                        value={lease.monthlyRent.toFixed(2)}
                      />
                    )}
                    {fields.map(({ name, label, Icon }) => (
                      <MoneyFields
                        key={name}
                        label={label}
                        Icon={Icon}
                        value={inputs[name]}
                        invalid={invalidFields.includes(name)}
                        onChange={(value) => changeAmount(name, value)}
                      />
                    ))}
                  </div>
                </fieldset>
              </div>
            ))}

            <fieldset className="min-w-0">
              <legend className={headingClass}>Income</legend>
              <MoneyFields
                label="Gross monthly income"
                Icon={CreditCard}
                value={inputs.income}
                invalid={invalidFields.includes("income")}
                onChange={(value) => changeAmount("income", value)}
              />
              <div
                className="mt-3 flex flex-wrap items-center gap-1.5"
                role="group"
                aria-label="Income presets"
              >
                <span className="text-muted-foreground mr-1 text-xs">Try</span>
                {incomePresets.map((amount) => (
                  <Button
                    key={amount}
                    type="button"
                    variant="outline"
                    size="sm"
                    className="aria-pressed:border-primary aria-pressed:bg-accent rounded-full"
                    aria-pressed={estimate?.income === amount * 100}
                    onClick={() => changeAmount("income", String(amount))}
                  >
                    {expenseCurrency.format(amount)}
                  </Button>
                ))}
              </div>
            </fieldset>
          </div>
        </section>

        <section
          aria-labelledby="expense-summary-title"
          className={`${panelClass} lg:sticky lg:top-24`}
        >
          <ExpenseSummary estimate={estimate} />
        </section>
      </div>

      <p className="text-muted-foreground mt-5 text-xs leading-relaxed">
        The {housingBenchmark}% benchmark compares estimated housing costs with
        gross monthly income.
      </p>
    </div>
  );
}
