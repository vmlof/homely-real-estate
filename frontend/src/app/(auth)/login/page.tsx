import type { Metadata } from "next";
import { LoginForm } from "@/features/auth/components/login-form";
import { LogoutButton } from "@/features/auth/components/logout-button";
import { getSession, hasPendingLogout } from "@/lib/session";
import { safeReturnTo } from "@/lib/navigation";
import { authErrorMessage } from "@/lib/api-errors";
import { redirect } from "next/navigation";

export const metadata: Metadata = { title: "Log in" };

interface Props {
  searchParams: Promise<{ returnTo?: string }>;
}

export default async function Page({ searchParams }: Props) {
  let session;
  let error: string | undefined;

  try {
    session = await getSession();
  } catch (failure) {
    error = authErrorMessage(failure);
  }

  const { returnTo } = await searchParams;
  if (session) redirect(safeReturnTo(returnTo, session.user.role));
  const pendingLogout = await hasPendingLogout();

  return (
    <>
      {error && (
        <p role="alert" className="text-destructive mb-4 text-sm">
          {error}
        </p>
      )}
      {pendingLogout && (
        <div className="mb-4 space-y-2 text-sm">
          <p>
            Local access blocked. Exit still needs to be confirmed by the
            service.
          </p>
          <LogoutButton />
        </div>
      )}
      <LoginForm returnTo={returnTo} />
    </>
  );
}
