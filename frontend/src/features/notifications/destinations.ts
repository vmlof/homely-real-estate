import { Role } from "@/lib/auth/auth-types";
import type { RealtimeNotification } from "./types";

export const notificationDestinations = {
  "application.approved": {
    role: Role.Tenant,
    href: "/tenants/applications",
    label: "View applications",
  },
  "application.denied": {
    role: Role.Tenant,
    href: "/tenants/applications",
    label: "View applications",
  },
  "application.created": {
    role: Role.Manager,
    href: "/managers/applications",
    label: "View applications",
  },
  "lease.termination.requested": {
    role: Role.Manager,
    href: "/managers/applications#lease-termination-requests",
    label: "View request",
  },
  "lease.termination.approved": {
    role: Role.Tenant,
    href: "/tenants/residences",
    label: "View lease",
  },
  "lease.termination.denied": {
    role: Role.Tenant,
    href: "/tenants/residences",
    label: "View lease",
  },
  "property.monitoring.report.generated": {
    role: Role.Manager,
    href: "/managers/properties",
    label: "View properties",
  },
  FavoritePriceDrop: {
    role: Role.Tenant,
    href: "/tenants/favorites",
    label: "View property",
  },
} satisfies Record<
  RealtimeNotification["type"],
  { role: Role; href: string; label: string }
>;

export function getNotificationDestination(notification: RealtimeNotification) {
  const destination = notificationDestinations[notification.type];
  const { type, referenceId } = notification;

  if (
    type === "lease.termination.requested" &&
    typeof referenceId === "number"
  ) {
    return {
      ...destination,
      href: `/managers/applications#termination-request-${referenceId}`,
    };
  }

  if (
    (type === "lease.termination.approved" ||
      type === "lease.termination.denied") &&
    typeof referenceId === "number"
  ) {
    return { ...destination, href: `/tenants/residences/${referenceId}` };
  }

  if (
    notification.type === "FavoritePriceDrop" &&
    typeof notification.referenceId === "number"
  ) {
    return { ...destination, href: `/search/${notification.referenceId}` };
  }

  return destination;
}
