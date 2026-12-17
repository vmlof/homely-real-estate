import { z } from "zod";

const terminationDateWindowSchema = z.object({
  min: z.iso.date(),
  max: z.iso.date(),
});

const terminationRequestSchema = z.object({
  id: z.int().positive(),
  status: z.enum(["Pending", "Approved", "Denied"]),
  requestedEndDate: z.iso.date(),
  leaseEndDateAtSubmission: z.iso.date(),
  message: z.string().nullable(),
  submittedAt: z.iso.datetime({ offset: true }),
  approvedEndDate: z.iso.date().nullable(),
  decidedAt: z.iso.datetime({ offset: true }).nullable(),
});

export const tenantTerminationSchema = z.object({
  history: z.array(terminationRequestSchema),
  requestWindow: terminationDateWindowSchema.nullable(),
});

export const managerTerminationSchema = z.array(
  z.object({
    request: terminationRequestSchema,
    propertyName: z.string(),
    tenantName: z.string(),
    leaseEndDate: z.iso.date(),
    approvalWindow: terminationDateWindowSchema.nullable(),
  }),
);

export const createTerminationSchema = z.object({
  requestedEndDate: z.iso.date(),
  message: z.string().trim().max(1000).optional(),
});

export const terminationDecisionSchema = z.discriminatedUnion("kind", [
  z.object({ kind: z.literal("approve"), endDate: z.iso.date() }),
  z.object({ kind: z.literal("deny") }),
]);

export const createdTerminationSchema = z.object({ id: z.int().positive() });

export type TerminationRequest = z.infer<typeof terminationRequestSchema>;
export type TenantTermination = z.infer<typeof tenantTerminationSchema>;
export type ManagerTerminationRequest = z.infer<
  typeof managerTerminationSchema
>[number];
export type TerminationDateWindow = z.infer<typeof terminationDateWindowSchema>;
export type TerminationDecision = z.infer<typeof terminationDecisionSchema>;
