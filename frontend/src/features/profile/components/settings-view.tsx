"use client";

import { useQuery } from "@tanstack/react-query";
import { Button } from "@/components/ui/button";
import { useSession } from "@/features/auth/queries";
import type { SessionUser } from "@/lib/auth/auth-types";
import { isApiError } from "@/lib/http/api-error";
import { settingsOptions } from "../queries";
import { SettingsForm } from "./settings-form";

type SettingsViewProps = {
  user: SessionUser;
  title: string;
  accountType: string;
  managerLayout?: boolean;
};

const sessionError = "A valid session is required to view your settings.";

export default function SettingsView(props: SettingsViewProps) {
  const session = useSession();
  const current = session.data?.user;
  const matchesAccount =
    current?.id === props.user.id && current.role === props.user.role;

  const { data, error, isPending, isFetching, refetch } = useQuery({
    ...settingsOptions(props.user),
    enabled: matchesAccount && !session.isError,
  });

  if (session.isPending) return <p role="status">Checking your session…</p>;

  if (!matchesAccount || session.isError)
    return <p role="alert">{sessionError}</p>;

  if (isPending) return <p role="status">Loading settings…</p>;

  if (isApiError(error) && (error.isUnauthorized || error.isForbidden)) {
    return <p role="alert">{sessionError}</p>;
  }

  return (
    <>
      {error && (
        <div className="mb-5 flex flex-wrap items-center gap-3">
          <p role="alert">Unable to load the latest settings.</p>
          <Button
            type="button"
            variant="outline"
            disabled={isFetching}
            onClick={() => void refetch()}
          >
            Try again
          </Button>
        </div>
      )}
      {data && (
        <SettingsForm key={props.user.id} {...props} savedValues={data} />
      )}
    </>
  );
}
