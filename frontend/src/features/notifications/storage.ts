import {
  storedNotificationSchema,
  type RealtimeNotification,
  type StoredNotification,
} from "./types";

const capacity = 30;
export const emptyNotifications: readonly StoredNotification[] = [];

export function createNotificationStore(account: string) {
  const key = `homely-notifications:${account}`;
  const listeners = new Set<() => void>();
  let items: readonly StoredNotification[] | undefined;

  function getSnapshot() {
    if (items !== undefined) return items;
    try {
      const raw = window.sessionStorage.getItem(key);
      const saved = storedNotificationSchema.array().safeParse(
        JSON.parse(raw ?? "[]"),
      );
      if (saved.success) {
        items = saved.data.slice(0, capacity);
        return items;
      }
    } catch {
    }

    items = emptyNotifications;
    return items;
  }

  function save(next: readonly StoredNotification[]) {
    items = next;
    try {
      if (next.length) window.sessionStorage.setItem(key, JSON.stringify(next));
      else window.sessionStorage.removeItem(key);
    } catch {
    }
    listeners.forEach((notify) => notify());
  }

  return {
    getSnapshot,
    subscribe(listener: () => void) {
      listeners.add(listener);
      return () => listeners.delete(listener);
    },
    add(notification: RealtimeNotification) {
      const id = JSON.stringify([
        notification.type,
        notification.referenceId,
        notification.occurredAtUtc,
        notification.title,
        notification.message,
      ]);
      const current = getSnapshot();
      if (current.some((item) => item.id === id)) return;
      save([{ ...notification, id, read: false }, ...current].slice(0, capacity));
      return id;
    },
    markRead(id: string) {
      const current = getSnapshot();
      if (!current.some((item) => item.id === id && !item.read)) return;
      save(current.map((item) => (item.id === id ? { ...item, read: true } : item)));
    },
    markAllRead() {
      const current = getSnapshot();
      if (current.some((item) => !item.read)) {
        save(current.map((item) => ({ ...item, read: true })));
      }
    },
    clear() {
      save(emptyNotifications);
    },
  };
}
