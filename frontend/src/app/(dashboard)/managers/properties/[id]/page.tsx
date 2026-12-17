"use client";

import Header from "@/components/Header";
import Loading from "@/components/Loading";
import { useSession } from "@/features/auth/queries";
import { usePropertyLeases } from "@/features/leases/queries";
import { useManagedProperty } from "@/features/properties/queries";
import { Role } from "@/lib/auth/auth-types";
import { isApiError } from "@/lib/http/api-error";
import { ArrowLeft } from "lucide-react";
import Link from "next/link";
import { useParams } from "next/navigation";
import PropertyTenantsOverview from "./property-tenants-overview";
import styles from "./property-tenants.module.css";

export default function PropertyTenants() {
  const { id } = useParams<{ id: string }>();
  const session = useSession();

  const {
    data: property,
    error: propertyError,
    isLoading: propertyLoading,
  } = useManagedProperty(id);
  const {
    data: leases,
    isLoading: leasesLoading,
    isError: leasesError,
  } = usePropertyLeases(id);
  if (session.isPending || propertyLoading || leasesLoading) {
    return <Loading />;
  }

  if (session.data?.user?.role !== Role.Manager) {
    return (
      <div className="dashboard-container" role="alert">
        {session.isError
          ? "Unable to verify your session. Please try again."
          : "A manager session is required."}
      </div>
    );
  }

  if (!property) {
    return (
      <div className="dashboard-container">
        <p>
          {isApiError(propertyError) && propertyError.isNotFound
            ? "Property not found."
            : "Unable to load the property."}
        </p>
        <Link href="/managers/properties">Back to Properties</Link>
      </div>
    );
  }

  return (
    <div className={styles.content}>
      <Link
        href="/managers/properties"
        className={styles.backLink}
        scroll={false}
      >
        <ArrowLeft size={16} aria-hidden="true" />
        Back to Properties
      </Link>

      <div className={styles.title}>
        <Header
          title={property.name || "My Property"}
          subtitle="Manage tenants and leases for this property."
        />
      </div>

      <PropertyTenantsOverview leases={leases} leasesError={leasesError} />
    </div>
  );
}
