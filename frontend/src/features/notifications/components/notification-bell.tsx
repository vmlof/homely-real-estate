"use client";

import { Bell } from "lucide-react";
import Link from "next/link";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import styles from "@/app/(dashboard)/dashboard.module.css";
import { getNotificationDestination } from "../destinations";
import { useNotifications } from "../notifications-provider";

const dateFormat = new Intl.DateTimeFormat("en-US", {
  month: "short",
  day: "numeric",
  hour: "numeric",
  minute: "2-digit",
});

export default function NotificationBell() {
  const { notifications, markRead, markAllRead } = useNotifications();
  const unread = notifications.filter(({ read }) => !read).length;

  return (
    <DropdownMenu>
      <DropdownMenuTrigger
        aria-label={
          unread ? `Notifications, ${unread} unread` : "Notifications"
        }
        className="border-border bg-card text-foreground hover:bg-accent focus-visible:outline-ring relative grid size-10 shrink-0 cursor-pointer place-items-center rounded-full border focus-visible:outline-2 focus-visible:outline-offset-2"
      >
        <Bell size={17} aria-hidden="true" />
        {unread > 0 && (
          <span
            aria-hidden="true"
            className="bg-primary text-primary-foreground ring-background absolute -top-1 -right-1 flex h-5 min-w-5 items-center justify-center rounded-full px-1 text-[10px] font-semibold tabular-nums ring-2"
          >
            {unread}
          </span>
        )}
      </DropdownMenuTrigger>
      <DropdownMenuContent
        align="end"
        sideOffset={10}
        aria-label="Recent notifications"
        className={`${styles.theme} border-border w-80 max-w-[calc(100vw-2rem)] rounded-xl border p-1.5 shadow-lg ring-0`}
      >
        <div className="text-foreground flex items-center justify-between gap-2 px-2 py-1.5">
          <p className="text-sm font-semibold">Notifications</p>
          <DropdownMenuItem
            disabled={unread === 0}
            closeOnClick={false}
            onClick={markAllRead}
            className="text-primary cursor-pointer text-xs font-medium"
          >
            Mark all as read
          </DropdownMenuItem>
        </div>
        <DropdownMenuSeparator />
        {notifications.length === 0 && (
          <p className="text-muted-foreground px-2 py-4 text-sm">
            No notifications yet.
          </p>
        )}
        {notifications.map((notification) => (
          <DropdownMenuItem
            key={notification.id}
            render={
              <Link href={getNotificationDestination(notification).href} />
            }
            onClick={() => markRead(notification.id)}
            className="text-foreground cursor-pointer items-start gap-2.5 px-2 py-2.5"
          >
            <span
              aria-hidden="true"
              className={`mt-1.5 size-1.5 shrink-0 rounded-full ${notification.read ? "" : "bg-primary"}`}
            />
            <span className="wrap-break-words min-w-0">
              {!notification.read && <span className="sr-only">Unread: </span>}
              <span className="block font-medium">{notification.title}</span>
              <span className="text-muted-foreground mt-0.5 block text-xs leading-relaxed">
                {notification.message}
              </span>
              <time
                dateTime={notification.occurredAtUtc}
                className="text-muted-foreground mt-1 block text-xs"
              >
                {dateFormat.format(new Date(notification.occurredAtUtc))}
              </time>
            </span>
          </DropdownMenuItem>
        ))}
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
