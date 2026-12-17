import { getPortfolioOverview } from "@/features/manager-insights/server/queries";
import { managerInsightResponse } from "@/features/manager-insights/server/route-response";

export function GET() {
  return managerInsightResponse(getPortfolioOverview);
}
