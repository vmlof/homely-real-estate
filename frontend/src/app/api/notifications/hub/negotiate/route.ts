import { proxyNotificationHub } from "@/features/notifications/server/proxy";

export const runtime = "nodejs";

export function POST(request: Request) {
  return proxyNotificationHub(request, "negotiate");
}
