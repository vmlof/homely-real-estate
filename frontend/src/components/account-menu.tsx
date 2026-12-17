"use client";

import Link from "next/link";
import { ChevronDown } from "lucide-react";
import { Role, roleHome, type SessionUser } from "@/lib/navigation";
import { cn } from "cn";
import { LogoutButton } from "@/features/auth/components/logout-button";
import { Avatar, AvatarFallback } from "./ui/avatar";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "./ui/dropdown-menu";

const menuItemClassName =
  "cursor-pointer rounded-sm px-2 py-1.5 hover:bg-primary-700 hover:text-primary-100 focus:bg-primary-700 focus:text-primary-100 data-highlighted:bg-primary-700 data-highlighted:text-primary-100";

interface Props {
  user: SessionUser;
  displayName: string | null;
  menuClassName?: string;
  compact?: boolean;
}

export function AccountMenu({
  user,
  displayName,
  menuClassName,
  compact,
}: Props) {
  return (
    <DropdownMenu>
      <DropdownMenuTrigger
        className="flex items-center gap-2 rounded-full focus-visible:outline-2 focus-visible:outline-offset-2"
        aria-label={`User menu: ${user.email} (${user.role})`}
      >
        <Avatar className="size-10">
          <AvatarFallback className="bg-primary-600 text-white">
            {user.role[0]}
          </AvatarFallback>
        </Avatar>
        <span className="hidden max-w-48 min-w-0 truncate text-sm sm:inline">
          {displayName || user.email}
        </span>
        {compact && <ChevronDown size={14} aria-hidden />}
      </DropdownMenuTrigger>
      <DropdownMenuContent
        align="end"
        className={cn(
          "border-primary-200 text-primary-700 w-auto min-w-32 rounded-md border bg-white ring-0",
          menuClassName,
        )}
      >
        {compact && (
          <div
            className="px-3.5 py-2.5 text-[11px]"
            data-slot="listing-account-identity"
          >
            <p className="truncate font-medium">{displayName || user.email}</p>
          </div>
        )}
        {compact && user.role === Role.Tenant && (
          <DropdownMenuItem
            className={menuItemClassName}
            render={<Link href="/tenants/applications" />}
          >
            My Rental Applications
          </DropdownMenuItem>
        )}
        <DropdownMenuItem
          className={`${menuItemClassName} font-bold`}
          render={<Link href={roleHome[user.role]} scroll={false} />}
        >
          {compact && user.role === Role.Tenant
            ? "Saved Properties"
            : "Go to Dashboard"}
        </DropdownMenuItem>
        <DropdownMenuSeparator className="bg-primary-200" />
        <DropdownMenuItem
          className={menuItemClassName}
          render={
            <Link
              href={
                user.role === Role.Manager
                  ? "/managers/settings"
                  : "/tenants/settings"
              }
              scroll={false}
            />
          }
        >
          {compact ? "Account Settings" : "Settings"}
        </DropdownMenuItem>
        <LogoutButton asMenuItem className={menuItemClassName} />
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
