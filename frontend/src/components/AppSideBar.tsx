"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { PanelLeftClose, PanelLeftOpen, X } from "lucide-react";
import { Role, roleHome, roleLinks } from "@/lib/navigation";
import styles from "@/app/(dashboard)/dashboard.module.css";
import { Button } from "./ui/button";
import {
  Sidebar,
  SidebarHeader,
  SidebarContent,
  SidebarMenu,
  SidebarMenuItem,
  SidebarMenuButton,
  useSidebar,
} from "./ui/sidebar";

interface AppSidebarProps {
  role: Role;
  fontClassName: string;
}

export default function AppSideBar({ role, fontClassName }: AppSidebarProps) {
  const pathname = usePathname();
  const { open, openMobile, isMobile, setOpenMobile, toggleSidebar } =
    useSidebar();
  const expanded = isMobile ? openMobile : open;
  const ToggleIcon = isMobile ? X : expanded ? PanelLeftClose : PanelLeftOpen;

  return (
    <Sidebar
      collapsible="icon"
      className={`${styles.theme} ${styles.sidebar} ${fontClassName}`}
    >
      <SidebarHeader className={styles.sidebarHeader}>
        <div
          className={
            expanded
              ? "flex items-center justify-between gap-2"
              : "flex flex-col items-center gap-3"
          }
        >
          <Link
            href="/landing"
            aria-label="Homely home"
            className={styles.brand}
            onClick={() => setOpenMobile(false)}
          >
            <span className={styles.brandMark} aria-hidden="true">
              H
            </span>
            {expanded && <span>HOMELY</span>}
          </Link>
          <Button
            type="button"
            variant="outline"
            size="icon-sm"
            onClick={toggleSidebar}
            aria-label={expanded ? "Close sidebar" : "Open sidebar"}
            aria-expanded={expanded}
          >
            <ToggleIcon aria-hidden="true" />
          </Button>
        </div>
        {expanded && (
          <span className={styles.sidebarLabel}>
            {role === Role.Manager ? "Manager workspace" : "Tenant workspace"}
          </span>
        )}
      </SidebarHeader>
      <SidebarContent className={expanded ? "px-4" : "px-2"}>
        <nav aria-label="Dashboard sections">
          <SidebarMenu className="gap-1">
            {roleLinks[role].map(({ Icon, href, label }) => {
              const isActive =
                pathname === href ||
                pathname.startsWith(href + "/") ||
                (href === roleHome[Role.Manager] &&
                  pathname === "/managers/newproperty");

              return (
                <SidebarMenuItem key={href}>
                  <SidebarMenuButton
                    isActive={isActive}
                    render={
                      <Link href={href} onClick={() => setOpenMobile(false)} />
                    }
                    tooltip={label}
                    aria-label={label}
                    aria-current={
                      isActive
                        ? pathname === href
                          ? "page"
                          : "location"
                        : undefined
                    }
                    className={`${styles.sidebarLink} h-11 rounded-sm px-3 group-data-[collapsible=icon]:mx-auto`}
                  >
                    <Icon aria-hidden="true" />
                    {expanded && <span>{label}</span>}
                  </SidebarMenuButton>
                </SidebarMenuItem>
              );
            })}
          </SidebarMenu>
        </nav>
      </SidebarContent>
    </Sidebar>
  );
}
