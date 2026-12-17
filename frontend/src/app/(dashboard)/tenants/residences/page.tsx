import type { Metadata } from "next";
import { getResidences } from "@/features/residences/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { requireUser } from "@/lib/session";
import ResidenceCard from "./residence-card";

export const metadata: Metadata = { title: "Residences" };

export default async function Residences() {
  const user = await requireUser(Role.Tenant);
  const residences = await getResidences();
  const activeLeases = residences.filter(
    ({ status }) => status === "Active",
  ).length;

  return (
    <div className="mx-auto max-w-5xl">
      <header className="border-border flex flex-wrap items-end justify-between gap-3 border-b pb-6">
        <div>
          <h1>Residences</h1>
          <p className="text-muted-foreground mt-2 text-sm">
            View your homes, lease details, and rent.
          </p>
        </div>
        <p className="text-muted-foreground text-sm">
          <strong className="text-foreground">{activeLeases}</strong>{" "}
          {activeLeases === 1 ? "active lease" : "active leases"}
        </p>
      </header>

      <section aria-labelledby="residence-list" className="mt-7">
        <h2
          id="residence-list"
          className="text-muted-foreground mb-3 text-xs font-semibold tracking-wider uppercase"
        >
          Your residences
        </h2>
        {residences.length ? (
          <ul className="grid gap-4">
            {residences.map((residence) => (
              <li key={residence.leaseId}>
                <ResidenceCard residence={residence} tenantId={user.id} />
              </li>
            ))}
          </ul>
        ) : (
          <p className="border-border bg-card text-muted-foreground rounded-xl border p-5 text-sm">
            You have no residences yet.
          </p>
        )}
      </section>
    </div>
  );
}
