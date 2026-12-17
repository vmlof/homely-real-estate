import {
  HubConnectionBuilder,
  HttpTransportType,
  LogLevel,
} from "@microsoft/signalr";
import {
  getPublicHubUrl,
  notificationAccountHeader,
  notificationHubPath,
  notificationTokenPath,
} from "./protocol";

export function createNotificationConnection(
  account: string,
  signal: AbortSignal,
) {
  const builder = new HubConnectionBuilder()
    .withAutomaticReconnect()
    .configureLogging(LogLevel.None);
  const hubUrl = getPublicHubUrl();
  const headers = { [notificationAccountHeader]: account };

  if (hubUrl) {
    return builder
      .withUrl(hubUrl, {
        accessTokenFactory: async () => {
          const response = await fetch(notificationTokenPath, {
            headers,
            signal,
            credentials: "same-origin",
            cache: "no-store",
          });
          if (!response.ok) {
            throw new Error("Unable to authenticate notifications.");
          }
          const result: { accessToken?: unknown } = await response.json();
          if (typeof result.accessToken !== "string" || !result.accessToken) {
            throw new Error("Invalid notification access token.");
          }

          return result.accessToken;
        },
      })
      .build();
  }

  return builder
    .withUrl(notificationHubPath, {
      transport: HttpTransportType.LongPolling,
      headers,
    })
    .build();
}
