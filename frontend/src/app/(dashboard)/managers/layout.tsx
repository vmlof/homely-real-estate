import { requireUser } from "@/lib/session";
import { Role } from "@/lib/navigation";

export default async function ManagerLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  await requireUser(Role.Manager);
  return children;
}
