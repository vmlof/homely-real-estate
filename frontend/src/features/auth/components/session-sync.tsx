"use client";

import { useEffect, useRef } from "react";
import { usePathname, useRouter } from "next/navigation";
import { useQueryClient } from "@tanstack/react-query";
import { broadcastAuthChange } from "../mutations";
import { useSession } from "../queries";
import { sessionKey } from "../session-key";
import type { SessionUser } from "@/lib/auth/auth-types";
import { privateScope } from "@/lib/query/query-keys";

function getUserSignature(user: SessionUser | null): string {
  return user ? `${user.id}:${user.role}` : "anonymous";
}

function useInvalidateSessionOnRouteChange() {
  const pathname = usePathname();
  const queryClient = useQueryClient();
  const initialPath = useRef(pathname);

  useEffect(() => {
    if (initialPath.current === pathname) return;
    initialPath.current = pathname;

    void queryClient.invalidateQueries({ queryKey: sessionKey, exact: true });
  }, [pathname, queryClient]);
}

function useSyncAuthAcrossTabs() {
  const queryClient = useQueryClient();

  useEffect(() => {
    if (typeof BroadcastChannel === "undefined") return;

    const channel = new BroadcastChannel("homely-auth");
    channel.onmessage = () => {
      void queryClient.invalidateQueries({ queryKey: sessionKey, exact: true });
    };

    return () => channel.close();
  }, [queryClient]);
}

export default function SessionSync() {
  const router = useRouter();
  const queryClient = useQueryClient();
  const { data } = useSession(true);

  const settledUserRef = useRef<SessionUser | null | undefined>(undefined);

  useInvalidateSessionOnRouteChange();
  useSyncAuthAcrossTabs();

  useEffect(() => {
    if (!data) return;

    const previousUser = settledUserRef.current;
    const currentUser = data.user;
    settledUserRef.current = currentUser;

    if (previousUser === undefined) return;

    if (getUserSignature(previousUser) === getUserSignature(currentUser)) {
      return;
    }

    if (previousUser) {
      const previousScope = { queryKey: privateScope(previousUser) };

      void queryClient.cancelQueries(previousScope).then(() => {
        const latestUser = settledUserRef.current;
        const revertedToPrevious =
          latestUser !== undefined &&
          getUserSignature(latestUser) === getUserSignature(previousUser);

        if (!revertedToPrevious) {
          queryClient.removeQueries(previousScope);
        }
      });
    }

    router.refresh();
    broadcastAuthChange();
  }, [data, queryClient, router]);

  return null;
}
