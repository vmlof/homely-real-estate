import { API_URL } from "@/lib/api";

type Props = {
  params: Promise<{ id: string }>;
};

export async function GET(_request: Request, { params }: Props) {
  const { id } = await params;
  const response = await fetch(
    `${API_URL}/properties/${encodeURIComponent(id)}`,
    {
      cache: "no-store",
    },
  );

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
