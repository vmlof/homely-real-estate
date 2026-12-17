"use client";

import { useRouter } from "next/navigation";
import { Button } from "@/components/ui/button";
import { DropdownMenuItem } from "@/components/ui/dropdown-menu";
import { useLogoutMutation } from "../mutations";

interface Props {
  asMenuItem?: boolean;
  className?: string;
}

export function LogoutButton({ asMenuItem = false, className }: Props) {
  const router = useRouter();
  const { mutate: signOut, isPending: pending, error } = useLogoutMutation();

  const handleLogout = () =>
    signOut(undefined, {
      onSuccess: () => {
        router.replace("/landing");
        router.refresh();
      },
    });
  return (
    <div>
      {asMenuItem ? (
        <DropdownMenuItem
          closeOnClick={false}
          className={className}
          disabled={pending}
          onClick={handleLogout}
        >
          {pending ? "Signing out..." : "Sign out"}
        </DropdownMenuItem>
      ) : (
        <Button
          variant="outline"
          className={className}
          disabled={pending}
          onClick={handleLogout}
        >
          {pending ? "Signing out..." : "Sign out"}
        </Button>
      )}
      {error && (
        <p role="alert" className="max-w-sm text-sm text-red-600">
          {error.message}
        </p>
      )}
    </div>
  );
}
