export const notificationHubPath = "/api/notifications/hub";
export const notificationEvent = "ReceiveNotification";
export const notificationAccountHeader = "X-Homely-Account";
export const notificationTokenPath = "/api/notifications/token";

export function getPublicHubUrl(): string | undefined {
  const base = process.env.NEXT_PUBLIC_API_URL?.trim().replace(/\/+$/, "");
  if (!base) return;

  try {
    const url = new URL(base);
    const isLoopback = ["localhost", "127.0.0.1", "[::1]"].includes(url.hostname);
    if (url.protocol !== "https:" && !(isLoopback && url.protocol === "http:")) {
      return;
    }
    if (url.username || url.password || url.search || url.hash) return;
    return `${base}/hubs/notifications`;
  } catch {
    return;
  }
}
