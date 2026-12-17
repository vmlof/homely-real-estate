import { proxyNotificationHub } from "@/features/notifications/server/proxy";

export const runtime = "nodejs";

export function GET(request: Request) {
  return proxyNotificationHub(request, "transport");
}

export function POST(request: Request) {
  return proxyNotificationHub(request, "transport");
}

export function DELETE(request: Request) {
  return proxyNotificationHub(request, "transport");
}
