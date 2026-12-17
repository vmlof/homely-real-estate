import { redirect } from "next/navigation";
import { Role, roleHome } from "@/lib/navigation";
import { requireUser } from "@/lib/session";

export default async function ManagerPage() {
  await requireUser(Role.Manager);
  redirect(roleHome[Role.Manager]);
}
