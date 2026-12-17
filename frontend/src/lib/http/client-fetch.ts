import { responseError } from "@/lib/api-errors";
import { ApiError } from "./api-error";

export async function clientGet<T>(
  url: `/api/${string}`,
  signal?: AbortSignal,
): Promise<T> {
  const response = await fetch(url, {
    signal,
    cache: "no-store",
    credentials: "same-origin",
  });

  if (!response.ok) {
    const error = await responseError(response);
    throw new ApiError(error.status, error.message);
  }

  return response.json() as Promise<T>;
}
