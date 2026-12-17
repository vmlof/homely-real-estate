import { ArrowLeft } from "lucide-react";
import Link from "next/link";
import TenantTerminationSection from "@/features/lease-termination/components/tenant-termination-section";
import { getTenantTerminationRequests } from "@/features/lease-termination/server/queries";
import { getResidenceDetail } from "@/features/residences/server/queries";
import { Role } from "@/lib/auth/auth-types";
import { requireUser } from "@/lib/session";
import ResidenceCard from "../residence-card";

interface Props {
  params: Promise<{ id: string }>;
}

export default async function ResidenceDetail({ params }: Props) {
  const user = await requireUser(Role.Tenant);
  const { id } = await params;
  const { residence } = await getResidenceDetail(id);
  const termination = await getTenantTerminationRequests(residence.leaseId).catch(() => null);

  return (
    <div className="mx-auto max-w-5xl">
      <div className="text-primary mb-5 flex flex-wrap items-center justify-between gap-3 text-sm font-semibold underline-offset-4">
        <Link
          href="/tenants/residences"
          className="inline-flex items-center gap-2 hover:underline"
        >
          <ArrowLeft className="size-4" aria-hidden="true" />
          Back to residences
        </Link>
      </div>
      <ResidenceCard
        residence={residence}
        tenantId={user.id}
        detail
      />
      <TenantTerminationSection
        key={residence.leaseId}
        data={termination}
        leaseId={residence.leaseId}
        tenantId={user.id}
      />
    </div>
  );
}
