import type { Metadata } from "next";
import Link from "next/link";
import ExpenseCalculator from "@/features/expenses/expense-calculator";
import { getExpenses } from "@/features/expenses/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { requireUser } from "@/lib/session";

export const metadata: Metadata = { title: "Expenses" };

interface Props {
  searchParams: Promise<{ leaseId?: string | string[] }>;
}

export default async function ExpensesPage({ searchParams }: Props) {
  const user = await requireUser(Role.Tenant);
  const { leaseId } = await searchParams;
  const { leases, selectedLease } = await getExpenses(leaseId);

  if (!selectedLease) {
    return (
      <section className="mx-auto max-w-5xl">
        <h1>Expenses</h1>
        <div className="border-border bg-card mt-6 rounded-2xl border p-6">
          <h2 className="text-xl font-semibold">No active lease</h2>
          <p className="text-muted-foreground mt-2 text-sm">
            Monthly expenses are available once your lease starts.
          </p>
          <Link
            href="/tenants/residences"
            className="text-primary mt-4 inline-block text-sm font-semibold underline-offset-4 hover:underline"
          >
            View residences
          </Link>
        </div>
      </section>
    );
  }

  return (
    <ExpenseCalculator
      leases={leases}
      selectedLease={selectedLease}
      accountId={user.id}
    />
  );
}
