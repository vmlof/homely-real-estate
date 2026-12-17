import { z } from "zod";

const expenseLeaseSchema = z.object({
  leaseId: z.number(),
  propertyName: z.string(),
  monthlyRent: z.number().positive(),
});

export const expensesSchema = z.object({
  leases: z.array(expenseLeaseSchema),
  selectedLease: expenseLeaseSchema.nullable(),
});

export type ExpenseLease = z.output<typeof expenseLeaseSchema>;
