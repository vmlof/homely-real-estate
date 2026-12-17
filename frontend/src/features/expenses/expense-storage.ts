import { expenseDefaults, type ExpenseInputs } from "./expense-estimate";

const entries = ["fees", "water", "electricity", "gas", "internet"] as const;
const key = (accountId: string) => `homely:estimated-expenses:${accountId}`;
const updateEvent = "homely:estimated-expenses";

export function subscribeToSavedExpenses(listener: () => void) {
  window.addEventListener(updateEvent, listener);
  window.addEventListener("storage", listener);
  return () => {
    window.removeEventListener(updateEvent, listener);
    window.removeEventListener("storage", listener);
  };
}

export function readSavedExpenses(accountId: string) {
  try {
    return window.sessionStorage.getItem(key(accountId));
  } catch {
    return null;
  }
}

export function parseSavedExpenses(raw: string | null): ExpenseInputs {
  const inputs = { ...expenseDefaults };
  if (!raw) return inputs;

  try {
    const saved: unknown = JSON.parse(raw);
    if (saved && typeof saved === "object") {
      for (const field of entries) {
        const value: unknown = Reflect.get(saved, field);
        if (typeof value === "string") inputs[field] = value;
      }
    }
  } catch {
    return inputs;
  }

  return inputs;
}

export function saveEstimatedExpenses(
  accountId: string,
  inputs: ExpenseInputs,
) {
  try {
    const costs = Object.fromEntries(
      entries.map((field) => [field, inputs[field]]),
    );
    window.sessionStorage.setItem(key(accountId), JSON.stringify(costs));
    window.dispatchEvent(new Event(updateEvent));
  } catch {
  }
}
