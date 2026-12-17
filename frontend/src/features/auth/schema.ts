import { z } from "zod";

export const loginSchema = z.object({
  email: z.string().trim().min(1, "Email is required.").pipe(z.email()),
  password: z.string().min(1, "Password cannot be null"),
});

export const registerSchema = z
  .object({
    email: z.string().trim().pipe(z.email()),
    password: z.string().min(8, "Password must be at least 8 characters long."),
    confirmPassword: z.string().min(8, "Confirm your password"),
    username: z
      .string()
      .trim()
      .min(3, "Username must have at least 3 characters"),
    phoneNumber: z
      .string()
      .regex(/^\+[1-9]\d{1,14}$/, "Enter a phone number with country code."),
    role: z.enum(["0", "1"]).transform(Number),
  })
  .refine((data) => data.password === data.confirmPassword, {
    message: "Passwords do not match",
    path: ["confirmPassword"],
  });
