import { API_URL } from "@/lib/api";

export async function GET(request: Request) {
  const apiUrl = new URL(`${API_URL}/properties`);
  apiUrl.search = new URL(request.url).search;

  const response = await fetch(apiUrl, { cache: "no-store" });

  const headers = new Headers();
  const contentType = response.headers.get("content-type");
  if (contentType) {
    headers.set("Content-Type", contentType);
  }

  return new Response(response.body, {
    status: response.status,
    headers,
  });
}
