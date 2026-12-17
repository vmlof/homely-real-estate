export const expenseDefaults = {
  fees: "",
  water: "",
  electricity: "",
  gas: "",
  internet: "",
  income: "",
};

export type ExpenseInputs = typeof expenseDefaults;

export const incomePresets = [4500, 5000, 6500, 8000];
export const housingBenchmark = 30;

export const expenseCurrency = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
  trailingZeroDisplay: "stripIfInteger",
});

function amountInCents(value: string): number | null {
  const input = value.trim();
  if (input === "") return 0;

  const formatted = /^\d{1,3}(,\d{3}){1,2}(\.\d{0,2})?$/.test(input);
  const amount = formatted ? input.replaceAll(",", "") : input;
  if (!/^(?:\d{1,9}(?:\.\d{0,2})?|\.\d{1,2})$/.test(amount)) return null;

  const [dollars, cents = ""] = amount.split(".");
  return Number(dollars) * 100 + Number(cents.padEnd(2, "0"));
}

export function calculateExpenses(monthlyRent: number, inputs: ExpenseInputs) {
  const fields = (Object.keys(expenseDefaults) as (keyof ExpenseInputs)[]).map(
    (field) => ({ field, cents: amountInCents(inputs[field]) }),
  );
  const invalidFields = fields
    .filter(({ cents }) => cents === null)
    .map(({ field }) => field);
  if (invalidFields.length > 0) return { invalidFields, estimate: null };

  const rent = Math.round(monthlyRent * 100);
  const income = amountInCents(inputs.income) ?? 0;
  const bills = fields.reduce(
    (sum, { field, cents }) => (field === "income" ? sum : sum + (cents ?? 0)),
    0,
  );
  const total = rent + bills;

  return {
    invalidFields,
    estimate: {
      rent,
      bills,
      income,
      total,
      remaining: income - total,
      overBenchmark: income > 0 && total * 100 > income * housingBenchmark,
      incomeAtBenchmark: Math.ceil(total / housingBenchmark),
    },
  };
}

export type ExpenseEstimate = NonNullable<
  ReturnType<typeof calculateExpenses>["estimate"]
>;
