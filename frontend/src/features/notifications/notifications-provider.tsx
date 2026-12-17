"use client";

import { useQueryClient } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import {
  createContext,
  type ReactNode,
  useContext,
  useEffect,
  useMemo,
  useSyncExternalStore,
} from "react";
import { toast } from "sonner";
import {
  managerApplicationsKey,
  tenantApplicationsKey,
} from "@/features/applications/keys";
import { useSession } from "@/features/auth/queries";
import { sessionKey, type SessionPayload } from "@/features/auth/session-key";
import { favoriteKeys } from "@/features/favorites/keys";
import { managerInsightKeys } from "@/features/manager-insights/keys";
import { propertyKeys } from "@/features/properties/queries";
import { Role, type SessionUser } from "@/lib/auth/auth-types";
import { privateScope } from "@/lib/query/query-keys";
import { getNotificationDestination } from "./destinations";
import { createNotificationConnection } from "./hub-connection";
import { notificationEvent } from "./protocol";
import { createNotificationSound } from "./sound";
import { createNotificationStore, emptyNotifications } from "./storage";
import { notificationSchema, type StoredNotification } from "./types";

interface NotificationsProviderProps {
  user: SessionUser;
  children: ReactNode;
}

interface NotificationsContextValue {
  notifications: readonly StoredNotification[];
  markRead: (id: string) => void;
  markAllRead: () => void;
}

const NotificationsContext = createContext<NotificationsContextValue | null>(
  null,
);
const getServerSnapshot = () => emptyNotifications;
const restartDelayMs = 15_000;

export function useNotifications() {
  const context = useContext(NotificationsContext);
  if (!context) throw new Error("NotificationsProvider is required.");
  return context;
}

export default function NotificationsProvider({
  user: { id, role },
  children,
}: NotificationsProviderProps) {
  const accountKey = `${id}:${role}`;
  const store = useMemo(
    () => createNotificationStore(accountKey),
    [accountKey],
  );
  const stored = useSyncExternalStore(
    store.subscribe,
    store.getSnapshot,
    getServerSnapshot,
  );
  const router = useRouter();
  const queryClient = useQueryClient();
  const { data, isError } = useSession();
  const matchesAccount = data?.user?.id === id && data.user.role === role;

  useEffect(() => {
    if (data && !matchesAccount) store.clear();
  }, [data, matchesAccount, store]);

  useEffect(() => {
    if (!matchesAccount || isError) return;

    const lifetime = new AbortController();
    let hasConnected = false;
    let retryTimer: number | undefined;
    const toastIds = new Set<string | number>();
    const connection = createNotificationConnection(
      accountKey,
      lifetime.signal,
    );
    const playNotificationSound = createNotificationSound(lifetime.signal);

    function getCurrentUser() {
      const current =
        queryClient.getQueryData<SessionPayload>(sessionKey)?.user;
      if (
        !lifetime.signal.aborted &&
        current?.id === id &&
        current.role === role
      ) {
        return current;
      }
    }

    function refreshApplications(account: SessionUser) {
      const key =
        account.role === Role.Manager
          ? managerApplicationsKey(account)
          : tenantApplicationsKey(account);
      void queryClient.invalidateQueries({ queryKey: key, exact: true });
      if (account.role === Role.Manager) {
        void queryClient.invalidateQueries({
          queryKey: managerInsightKeys.portfolio(account),
        });
        void queryClient.invalidateQueries({
          queryKey: managerInsightKeys.listingHealth(account),
        });
      }
    }

    function refreshHousing() {
      void queryClient.invalidateQueries({ queryKey: propertyKeys.lists() });
      void queryClient.invalidateQueries({ queryKey: propertyKeys.details() });
    }

    function receive(payload: unknown) {
      const account = getCurrentUser();
      const parsed = notificationSchema.safeParse(payload);
      if (!account || !parsed.success) return;

      const notification = parsed.data;
      const destination = getNotificationDestination(notification);
      if (destination.role !== account.role) return;
      const notificationId = store.add(notification);
      if (!notificationId) return;
      void playNotificationSound();

      if (notification.type === "FavoritePriceDrop") {
        void queryClient.invalidateQueries({
          queryKey: favoriteKeys.all(account),
        });
        refreshHousing();
      } else if (notification.type === "property.monitoring.report.generated") {
        void queryClient.invalidateQueries({
          queryKey: [...privateScope(account), "properties"],
        });
      } else if (notification.type === "lease.termination.approved") {
        refreshHousing();
      } else if (notification.type.startsWith("application.")) {
        refreshApplications(account);
        if (notification.type === "application.approved") refreshHousing();
      }
      router.refresh();

      toastIds.add(
        toast(notification.title, {
          description: notification.message,
          action: {
            label: destination.label,
            onClick: () => {
              if (!getCurrentUser()) return;
              store.markRead(notificationId);
              router.push(destination.href);
            },
          },
          onDismiss: ({ id }) => toastIds.delete(id),
          onAutoClose: ({ id }) => toastIds.delete(id),
        }),
      );
    }

    function refreshAfterReconnect() {
      const account = getCurrentUser();
      if (!account) return;
      refreshApplications(account);
      if (account.role === Role.Tenant) {
        void queryClient.invalidateQueries({
          queryKey: favoriteKeys.all(account),
        });
        refreshHousing();
      }
      router.refresh();
    }

    async function start() {
      if (!getCurrentUser()) return;
      try {
        await connection.start();
        if (hasConnected) refreshAfterReconnect();
        hasConnected = true;
      } catch {
        scheduleRestart();
      }
    }

    function scheduleRestart() {
      if (!getCurrentUser() || retryTimer !== undefined) return;
      retryTimer = window.setTimeout(() => {
        retryTimer = undefined;
        void start();
      }, restartDelayMs);
    }

    connection.on(notificationEvent, receive);
    connection.onclose(scheduleRestart);
    connection.onreconnected(refreshAfterReconnect);
    void start();

    return () => {
      lifetime.abort();
      window.clearTimeout(retryTimer);
      connection.off(notificationEvent, receive);
      for (const toastId of toastIds) toast.dismiss(toastId);
      void connection.stop().catch(() => undefined);
    };
  }, [
    accountKey,
    id,
    isError,
    matchesAccount,
    queryClient,
    role,
    router,
    store,
  ]);

  return (
    <NotificationsContext.Provider
      value={{
        notifications: matchesAccount ? stored : emptyNotifications,
        markRead: store.markRead,
        markAllRead: store.markAllRead,
      }}
    >
      {children}
    </NotificationsContext.Provider>
  );
}
