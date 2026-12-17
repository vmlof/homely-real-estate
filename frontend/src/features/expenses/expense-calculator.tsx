"use client";

import { useRouter } from "next/navigation";
import { useTransition } from "react";

import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import type { ExpenseLease } from "./schema";
import ExpensePlanner from "./components/expense-planner";

interface ExpenseCalculatorProps {
  leases: ExpenseLease[];
  selectedLease: ExpenseLease;
  accountId: string;
}

export default function ExpenseCalculator({
  leases,
  selectedLease,
  accountId,
}: ExpenseCalculatorProps) {
  const router = useRouter();
  const [isPending, startTransition] = useTransition();

  function changeLease(value: string | null) {
    if (value === null || value === String(selectedLease.leaseId)) return;

    startTransition(() => {
      router.replace(`/tenants/expenses?leaseId=${encodeURIComponent(value)}`, {
        scroll: false,
      });
    });
  }

  return (
    <ExpensePlanner
      key={selectedLease.leaseId}
      accountId={accountId}
      lease={selectedLease}
      selector={
        leases.length > 1 ? (
          <Select
            value={String(selectedLease.leaseId)}
            onValueChange={changeLease}
            disabled={isPending}
          >
            <SelectTrigger aria-label="Active lease" aria-busy={isPending}>
              <SelectValue>{selectedLease.propertyName}</SelectValue>
            </SelectTrigger>
            <SelectContent>
              {leases.map((lease) => (
                <SelectItem key={lease.leaseId} value={String(lease.leaseId)}>
                  {lease.propertyName}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        ) : null
      }
    />
  );
}
