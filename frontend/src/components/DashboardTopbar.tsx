"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useQuery } from "@tanstack/react-query";
import { Plus, Search } from "lucide-react";
import { useSession } from "@/features/auth/queries";
import NotificationBell from "@/features/notifications/components/notification-bell";
import { settingsOptions } from "@/features/profile/queries";
import { Role, roleLinks, type SessionUser } from "@/lib/navigation";
import { AccountMenu } from "./account-menu";
import { SidebarTrigger } from "./ui/sidebar";
import styles from "@/app/(dashboard)/dashboard.module.css";

interface Props {
  user: SessionUser;
  displayName: string;
}

export default function DashboardTopbar({ user, displayName }: Props) {
  const pathname = usePathname();
  const { data: session } = useSession();
  const { data: cachedSettings } = useQuery({
    ...settingsOptions(user),
    enabled: false,
  });
  const current = session?.user;
  const matchesAccount = current?.id === user.id && current.role === user.role;
  const settings = matchesAccount ? cachedSettings : undefined;
  const isManager = user.role === Role.Manager;
  const isNewProperty = pathname === "/managers/newproperty";
  const isFavorites = pathname === "/tenants/favorites";

  const section = roleLinks[user.role].find(
    ({ href }) => pathname === href || pathname.startsWith(href + "/"),
  );

  return (
    <header className={styles.topbar}>
      <nav className={styles.breadcrumb} aria-label="Breadcrumb">
        <SidebarTrigger className="md:hidden" />
        <span className="hidden sm:inline">
          {isManager ? "Manager workspace" : "Tenant workspace"}
          {section || isNewProperty ? (
            <span aria-hidden="true"> / </span>
          ) : null}
        </span>
        <span aria-current="page">
          {isNewProperty ? "New property" : (section?.label ?? "Dashboard")}
        </span>
      </nav>
      <div className={styles.topbarActions}>
        {!isNewProperty && (
          <Link
            className={
              isFavorites
                ? `${styles.topbarAction} ${styles.favoritesSearch}`
                : styles.topbarAction
            }
            href={isManager ? "/managers/newproperty" : "/search"}
            aria-label={isManager ? "Add new property" : "Search properties"}
          >
            {isManager ? (
              <Plus size={16} aria-hidden="true" />
            ) : (
              <Search size={16} aria-hidden="true" />
            )}
            <span className="hidden sm:inline">
              {isManager ? "Add new property" : "Search properties"}
            </span>
          </Link>
        )}
        {(!session || matchesAccount) && <NotificationBell />}
        {(!session || matchesAccount) && (
          <AccountMenu
            user={settings ? { ...user, email: settings.email } : user}
            displayName={settings?.name ?? displayName}
            menuClassName={styles.accountMenu}
          />
        )}
      </div>
    </header>
  );
}
