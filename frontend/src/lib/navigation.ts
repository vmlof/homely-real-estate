import {
  Bell,
  Building,
  ChartLine,
  ChartPie,
  DollarSign,
  FileText,
  Heart,
  HomeIcon,
  LucideIcon,
  Settings,
  Star,
} from "lucide-react";
import { Role } from "./auth/auth-types";
export { Role };
export type { SessionUser } from "./auth/auth-types";

interface RoleNavItem {
  Icon: LucideIcon;
  href: string;
  label: string;
}

export const roleHome: Readonly<Record<Role, string>> = {
  [Role.Manager]: "/managers/properties",
  [Role.Tenant]: "/tenants/favorites",
};

export const roleLinks: Readonly<Record<Role, readonly RoleNavItem[]>> = {
  [Role.Manager]: [
    {
      Icon: Building,
      href: roleHome[Role.Manager],
      label: "Properties",
    },
    {
      Icon: FileText,
      href: "/managers/applications",
      label: "Applications",
    },
    {
      Icon: ChartPie,
      href: "/managers/portfolio",
      label: "Portfolio Overview",
    },
    {
      Icon: ChartLine,
      href: "/managers/listing-health",
      label: "Listing Health",
    },
    {
      Icon: Settings,
      href: "/managers/settings",
      label: "Settings",
    },
  ],
  [Role.Tenant]: [
    {
      Icon: Heart,
      href: roleHome[Role.Tenant],
      label: "Favorites",
    },
    {
      Icon: FileText,
      href: "/tenants/applications",
      label: "Applications",
    },
    {
      Icon: HomeIcon,
      href: "/tenants/residences",
      label: "Residences",
    },
    {
      Icon: Star,
      href: "/tenants/reviews",
      label: "Reviews",
    },
    {
      Icon: Bell,
      href: "/tenants/alerts",
      label: "Alerts",
    },
    {
      Icon: DollarSign,
      href: "/tenants/expenses",
      label: "Expenses",
    },
    {
      Icon: Settings,
      href: "/tenants/settings",
      label: "Settings",
    },
  ],
};

export function safeReturnTo(value: unknown, role: Role): string {
  if (typeof value !== "string") {
    return roleHome[role];
  }

  const isAllowedRoute = roleLinks[role].some((item) => item.href === value);
  return isAllowedRoute ? value : roleHome[role];
}
