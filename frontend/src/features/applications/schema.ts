import { z } from "zod";

export const approvalTermsSchema = z
  .object({
    startDate: z.iso.date(),
    durationMonths: z.number().int().positive(),
  })
  .refine(
    ({ startDate, durationMonths }) => {
      const year = Number(startDate.slice(0, 4));
      const month = Number(startDate.slice(5, 7));
      return durationMonths <= (9999 - year) * 12 + 12 - month;
    },
    {
      path: ["durationMonths"],
      message: "Enter a duration that gives the lease a valid end date.",
    },
  );

export type ApprovalTerms = z.output<typeof approvalTermsSchema>;

export const tenantApplicationSchema = z.object({
  id: z.number(),
  applicationDate: z.iso.datetime({ offset: true }),
  preferredMoveInDate: z.iso.date().nullable(),
  requestedLeaseMonths: z.union([z.literal(6), z.literal(12)]).nullish(),
  offeredSecurityDeposit: z.number().nullish(),
  offeredApplicationFee: z.number().nullish(),
  approvedAt: z.iso.datetime({ offset: true }).nullable(),
  status: z.enum(["Pending", "Approved", "Denied"]),
  property: z.object({
    id: z.number(),
    name: z.string(),
    photoUrls: z.array(z.string()),
    pricePerMonth: z.number(),
    city: z.string(),
    country: z.string(),
  }),
  manager: z.object({
    name: z.string(),
    email: z.string(),
    phoneNumber: z.string(),
  }),
  lease: z
    .object({
      id: z.number(),
      startDate: z.iso.date(),
      endDate: z.iso.date(),
    })
    .nullable(),
});

export type TenantApplication = z.infer<typeof tenantApplicationSchema>;

export const managerApplicationSchema = tenantApplicationSchema
  .omit({ manager: true })
  .extend({
    applicant: tenantApplicationSchema.shape.manager,
    message: z.string().nullable(),
  });

export type ManagerApplication = z.infer<typeof managerApplicationSchema>;
