import Image from "next/image";
import Link from "next/link";
import {
  ChartNoAxesCombined,
  House,
  CarFront,
  PawPrint,
  Plus,
} from "lucide-react";
import DashboardStats from "@/components/DashboardStats";
import Header from "@/components/Header";
import { managerHouseImage } from "@/features/manager/presentation";
import { getManagerProperties } from "@/features/manager/server/queries";
import { Role } from "@/lib/navigation";
import { requireUser } from "@/lib/session";
import dashboard from "../../dashboard.module.css";
import styles from "../manager.module.css";
import ManagerPropertyRow from "./manager-property-row";

const recentLimit = 3;
const propertiesPath = "/managers/properties";

interface Props {
  searchParams: Promise<{ view?: string }>;
}

export default async function Properties({ searchParams }: Props) {
  await requireUser(Role.Manager);

  const [{ view }, records] = await Promise.all([
    searchParams,
    getManagerProperties(),
  ]);

  const properties = (records ?? []).toSorted(
    (first, second) =>
      Date.parse(second.postedDate) - Date.parse(first.postedDate),
  );

  const showAll = view === "all";
  const visible = showAll ? properties : properties.slice(0, recentLimit);
  const withParking = properties.filter(
    (property) => property.isParkingIncluded,
  );

  const petFriendly = properties.filter((property) => property.isPetsAllowed);
  const reviewed = properties.filter((property) => property.numberOfReviews);
  const reviewCount = reviewed.reduce(
    (total, property) => total + (property.numberOfReviews ?? 0),
    0,
  );

  const now = new Date();

  const thisMonth = properties.filter((property) => {
    const posted = new Date(property.postedDate);
    return (
      posted.getUTCFullYear() === now.getUTCFullYear() &&
      posted.getUTCMonth() === now.getUTCMonth()
    );
  }).length;

  return (
    <section>
      <Header
        title="Your properties"
        subtitle="View and manage your property listings."
      />
      <DashboardStats
        items={[
          {
            label: "Property listings",
            value: properties.length,
            note: `${thisMonth} added this month`,
            Icon: House,
          },
          { label: "With parking", value: withParking.length, Icon: CarFront },
          { label: "Pet-friendly", value: petFriendly.length, Icon: PawPrint },
        ]}
      />

      <section className={styles.panel} aria-labelledby="listings-title">
        <div className={styles.panelHeader}>
          <h2 id="listings-title" className={styles.panelTitle}>
            <span className={dashboard.panelIcon}>
              <House size={17} aria-hidden="true" />
            </span>
            {showAll ? "All listings" : "Recent listings"}
          </h2>
          {properties.length > recentLimit && (
            <Link
              href={showAll ? propertiesPath : `${propertiesPath}?view=all`}
              className={styles.outlineAction}
              scroll={false}
            >
              {showAll ? "View recent" : "View all"}
            </Link>
          )}
        </div>

        {visible.length === 0 ? (
          <div className={styles.propertyEmpty}>
            <Image
              src={managerHouseImage}
              alt=""
              width={230}
              height={146}
              loading="eager"
              className={styles.emptyImage}
            />
            <div>
              <h3 className={styles.sectionTitle}>Create your first listing</h3>
              <p className="text-muted-foreground mt-1 mb-4 text-sm">
                Add a property to start managing it here.
              </p>
              <Link
                href="/managers/newproperty"
                className={styles.outlineAction}
              >
                <Plus size={15} aria-hidden="true" /> Add a property
              </Link>
            </div>
          </div>
        ) : (
          <ul className={styles.propertyList}>
            {visible.map((property, index) => (
              <ManagerPropertyRow
                key={property.id}
                property={property}
                eager={index === 0}
              />
            ))}
          </ul>
        )}
      </section>

      <section className="mt-7" aria-labelledby="performance-title">
        <h2 id="performance-title" className={styles.sectionTitle}>
          Performance at a glance
        </h2>
        <div className={`${styles.panel} mt-3 p-5`}>
          <h3 className={styles.panelTitle}>
            <span className={dashboard.panelIcon}>
              <ChartNoAxesCombined size={17} aria-hidden="true" />
            </span>
            Listing reviews
          </h3>
          <p className="text-muted-foreground mt-3 text-sm">
            {reviewCount > 0
              ? `${reviewCount} ${reviewCount === 1 ? "review" : "reviews"} across ${reviewed.length} ${reviewed.length === 1 ? "listing" : "listings"}.`
              : "Reviews will appear here as renters leave feedback on your listings."}
          </p>
        </div>
      </section>
    </section>
  );
}
