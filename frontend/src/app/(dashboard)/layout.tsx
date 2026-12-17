import { dehydrate, HydrationBoundary } from "@tanstack/react-query";
import { DM_Sans, Playfair_Display } from "next/font/google";
import type { CSSProperties } from "react";
import DashboardTopbar from "@/components/DashboardTopbar";
import { SidebarProvider } from "@/components/ui/sidebar";
import { Toaster } from "@/components/ui/sonner";
import AppSideBar from "@/components/AppSideBar";
import { sessionKey, type SessionPayload } from "@/features/auth/session-key";
import { getQueryClient } from "@/lib/query/query-client";
import { requireUser } from "@/lib/session";
import { getCurrentUserName } from "@/features/profile/server/queries";
import NotificationsProvider from "@/features/notifications/notifications-provider";
import styles from "./dashboard.module.css";

const dmSans = DM_Sans({ subsets: ["latin"], variable: "--dashboard-sans" });
const playfair = Playfair_Display({
  subsets: ["latin"],
  variable: "--dashboard-serif",
});

export default async function DashboardLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  const user = await requireUser();
  const displayName = await getCurrentUserName();
  const queryClient = getQueryClient();
  queryClient.setQueryData<SessionPayload>(sessionKey, { user });
  const fonts = `${dmSans.variable} ${playfair.variable}`;

  const dashboard = (
    <SidebarProvider
      className={`${styles.theme} ${styles.shell} ${fonts}`}
      style={
        {
          "--sidebar-width": "244px",
          "--sidebar-width-icon": "72px",
        } as CSSProperties
      }
    >
      <AppSideBar role={user.role} fontClassName={fonts} />
      <div className={styles.workspace}>
        <DashboardTopbar user={user} displayName={displayName} />
        <main className={styles.content}>{children}</main>
      </div>
      <Toaster />
    </SidebarProvider>
  );

  return (
    <HydrationBoundary state={dehydrate(queryClient)}>
      <NotificationsProvider user={user}>{dashboard}</NotificationsProvider>
    </HydrationBoundary>
  );
}
