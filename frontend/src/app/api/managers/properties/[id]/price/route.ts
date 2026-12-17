import { updatePropertyPrice } from "@/features/manager-insights/server/queries";
import { managerInsightResponse } from "@/features/manager-insights/server/route-response";
import {
  propertyIdSchema,
  updatePriceSchema,
} from "@/features/manager-insights/types";
import { AuthError } from "@/lib/api-errors";

export function PATCH(
  request: Request,
  { params }: { params: Promise<{ id: string }> },
) {
  return managerInsightResponse(async (accountId) => {
    const expectedAccount = request.headers.get("X-Account-Id");
    if (expectedAccount !== null && expectedAccount !== accountId) {
      throw new AuthError(403, "The session changed.");
    }

    const { id } = await params;
    const propertyId = propertyIdSchema.safeParse(id ? Number(id) : NaN);
    const payload = updatePriceSchema.safeParse(
      await request.json().catch(() => undefined),
    );
    if (!propertyId.success || !payload.success) {
      throw new AuthError(
        400,
        "Enter a valid property ID and a positive monthly rent with up to two decimal places.",
      );
    }

    await updatePropertyPrice(propertyId.data, payload.data);
  });
}
