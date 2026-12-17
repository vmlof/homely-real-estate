import type { Metadata } from "next";
import { SignupForm } from "@/features/auth/components/signup-form";
import { safeReturnTo } from "@/lib/navigation";
import { authErrorMessage } from "@/lib/api-errors";
import { getSession } from "@/lib/session";
import { redirect } from "next/navigation";

export const metadata: Metadata = { title: "Create an account" };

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

  return (
    <>
      {error && (
        <p role="alert" className="text-destructive mb-4 text-sm">
          {error}
        </p>
      )}
      <SignupForm returnTo={returnTo} />
    </>
  );
}
