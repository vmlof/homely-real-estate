"use client";

import { QueryClientProvider } from "@tanstack/react-query";
import SessionSync from "@/features/auth/components/session-sync";
import { getQueryClient } from "@/lib/query/query-client";
import StoreProvider from "@/state/redux";

const Providers = ({ children }: { children: React.ReactNode }) => {
  return (
    <StoreProvider>
      <QueryClientProvider client={getQueryClient()}>
        <SessionSync />
        {children}
      </QueryClientProvider>
    </StoreProvider>
  );
};

export default Providers;
