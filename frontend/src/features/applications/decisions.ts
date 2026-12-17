import type { ApprovalTerms } from "./schema";

export const ApplicationDecision = {
  Approve: "approve",
  Deny: "deny",
} as const;

export type ApplicationReviewDecision =
  | { kind: typeof ApplicationDecision.Approve; terms: ApprovalTerms }
  | { kind: typeof ApplicationDecision.Deny };
