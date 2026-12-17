import { z } from "zod";

export const notificationSchema = z
  .object({
    type: z.enum([
      "application.approved",
      "application.denied",
      "application.created",
      "lease.termination.requested",
      "lease.termination.approved",
      "lease.termination.denied",
      "property.monitoring.report.generated",
      "FavoritePriceDrop",
    ]),
    title: z.string(),
    message: z.string(),
    referenceId: z.union([z.int().positive(), z.uuid()]).nullable(),
    occurredAtUtc: z.iso.datetime(),
  })
  .refine(
    ({ type, referenceId }) =>
      (type !== "FavoritePriceDrop" &&
        !type.startsWith("lease.termination.")) ||
      typeof referenceId === "number",
  );

export type RealtimeNotification = z.infer<typeof notificationSchema>;

export const storedNotificationSchema = notificationSchema.safeExtend({
  id: z.string(),
  read: z.boolean(),
});

export type StoredNotification = z.infer<typeof storedNotificationSchema>;
