import { z } from "zod";

export const currentUserSchema = z.object({
  id: z.number().int(),
  name: z.string().trim().min(1),
  email: z.email(),
  role: z.union([z.literal(0), z.literal(1)]),
});

export const settingsSchema = z.object({
  name: z.string().trim().min(1, "Name is required").max(150),
  email: z.email("Invalid email address").max(100),
  phoneNumber: z
    .string()
    .regex(
      /^\+[1-9]\d{1,14}$/,
      "Enter a phone number with country code, such as +5511999999999.",
    ),
});

export type SettingsFormData = z.infer<typeof settingsSchema>;

const optionalPassword = z
  .string()
  .optional()
  .transform((value) => (value === "" ? undefined : value));

export const updateSettingsSchema = settingsSchema
  .extend({
    currentPassword: optionalPassword,
    newPassword: optionalPassword,
    confirmPassword: optionalPassword,
  })
  .superRefine(({ currentPassword, newPassword, confirmPassword }, ctx) => {
    if (!currentPassword && !newPassword && !confirmPassword) return;

    if (!currentPassword) {
      ctx.addIssue({
        code: "custom",
        path: ["currentPassword"],
        message: "Current password is required.",
      });
    }

    if (!newPassword) {
      ctx.addIssue({
        code: "custom",
        path: ["newPassword"],
        message: "New password is required.",
      });
    } else if (newPassword.length < 8) {
      ctx.addIssue({
        code: "custom",
        path: ["newPassword"],
        message: "New password must be at least 8 characters.",
      });
    }

    if (!confirmPassword) {
      ctx.addIssue({
        code: "custom",
        path: ["confirmPassword"],
        message: "Password confirmation is required.",
      });
    } else if (newPassword && confirmPassword !== newPassword) {
      ctx.addIssue({
        code: "custom",
        path: ["confirmPassword"],
        message: "Passwords do not match.",
      });
    }
  });

export type UpdateSettingsInput = z.infer<typeof updateSettingsSchema>;
