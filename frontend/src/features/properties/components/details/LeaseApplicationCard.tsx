"use client";

import { Role } from "@/lib/auth/auth-types";
import { useSession } from "@/features/auth/queries";
import { useRouter } from "next/navigation";
import type { Property } from "@/types";
import type { LeaseOffer } from "../../lease-offers";
import LeaseCosts from "./LeaseCosts";
import LeaseTermSelect from "./LeaseTermSelect";
import { rentFormat } from "./PropertyOverview";
import styles from "./listing.module.css";

interface LeaseApplicationCardProps {
  property: Property;
  offers: LeaseOffer[];
  offer?: LeaseOffer;
  moveInDate: string;
  onMoveInDateChange: (date: string) => void;
  onTermChange: (months: LeaseOffer["months"]) => void;
  onOpenModal: () => void;
}

export default function LeaseApplicationCard({
  property,
  offers,
  offer,
  moveInDate,
  onMoveInDateChange,
  onTermChange,
  onOpenModal,
}: LeaseApplicationCardProps) {
  const router = useRouter();
  const { data: session, isFetching, isError, refetch } = useSession();
  const user = session?.user;

  function handleSubmit(event: React.SubmitEvent<HTMLFormElement>) {
    event.preventDefault();
    if (isError) {
      void refetch();
      return;
    }

    if (!user) {
      router.push(
        `/login?returnTo=${encodeURIComponent(`/search/${property.id}`)}`,
      );
      return;
    }

    if (user.role === Role.Tenant) onOpenModal();
  }

  function buttonLabel() {
    if (isFetching) return "Checking session…";
    if (isError) return "Retry session check";
    if (!user) return "Sign in to apply";
    if (user.role === Role.Manager) return "Only tenants can apply";
    return "Apply Now";
  }

  return (
    <aside className={styles.contact} aria-labelledby="contact-heading">
      <h2 id="contact-heading" className={styles.cardPrice}>
        {rentFormat.format(offer?.monthlyRent ?? property.pricePerMonth)}{" "}
        <small>/mo</small>
      </h2>
      <form className={styles.leaseForm} onSubmit={handleSubmit}>
        <label className={styles.leaseField}>
          Move-in date
          <input
            type="date"
            min={new Date().toISOString().slice(0, 10)}
            value={moveInDate}
            onChange={(event) => onMoveInDateChange(event.target.value)}
          />
        </label>
        <LeaseTermSelect
          offers={offers}
          selected={offer?.months}
          onChange={onTermChange}
        />
        <LeaseCosts property={property} offer={offer} />
        <button
          className={styles.primary}
          type="submit"
          disabled={isFetching || (!isError && user?.role === Role.Manager)}
          aria-haspopup={
            user?.role === Role.Tenant && !isError ? "dialog" : undefined
          }
        >
          {buttonLabel()}
        </button>
      </form>
    </aside>
  );
}
