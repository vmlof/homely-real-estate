"use client";

import Link from "next/link";
import { useParams } from "next/navigation";
import { NAVBAR_HEIGHT } from "@/lib/constants";
import { Role, type SessionUser } from "@/lib/navigation";
import { Heart, Plus, Search } from "lucide-react";
import { AccountMenu } from "./account-menu";
import { Button } from "./ui/button";
import { useFavorites } from "@/features/favorites/queries";

interface NavBarProps {
  user: SessionUser | null;
  displayName: string | null;
  showFavorites?: boolean;
  listingMenuClassName?: string;
}

export default function NavBar({
  user,
  displayName,
  showFavorites,
  listingMenuClassName,
}: NavBarProps) {
  const showSearch = user?.role !== Role.Manager;
  const isListing = Boolean(useParams<{ id?: string }>().id);

  return (
    <header
      className="bg-background fixed top-0 left-0 z-50 w-full border-b shadow-sm"
      style={{ height: `var(--homely-nav-height, ${NAVBAR_HEIGHT}px)` }}
      data-listing-nav={isListing || undefined}
    >
      <nav
        className="flex h-full items-center justify-between gap-2 px-3 sm:gap-4 sm:px-6"
        aria-label="Main navigation"
      >
        <div className="flex min-w-0 items-center gap-2 sm:gap-3">
          <Link
            href="/"
            className="flex items-center gap-2 font-bold text-black"
          >
            <span data-slot="brand-mark" aria-hidden="true">
              H
            </span>
            <span>HOMELY</span>
          </Link>
          <div
            className="flex items-center gap-1 sm:gap-2"
            data-slot="primary-links"
          >
            {showSearch && (
              <Link
                href="/search"
                aria-label="Search Properties"
                className="hover:bg-muted focus-visible:ring-ring inline-flex h-8 items-center gap-2 rounded-lg px-2 text-sm font-medium focus-visible:ring-2"
              >
                <Search className="size-4" aria-hidden="true" />
                <span className="hidden md:inline">Search Properties</span>
              </Link>
            )}
            {showFavorites && user?.role === Role.Tenant && (
              <Link
                href="/tenants/favorites"
                aria-label="Favorites"
                className="hover:bg-muted focus-visible:ring-ring inline-flex h-8 items-center gap-2 rounded-sm px-2 text-sm font-medium focus-visible:ring-2"
              >
                <Heart className="size-4" aria-hidden="true" />
                <span className="hidden md:inline">Favorites</span>
                {isListing && <ListingFavoriteCount />}
              </Link>
            )}
            {user?.role === Role.Manager && (
              <Link
                href="/managers/newproperty"
                aria-label="Add New Property"
                className="bg-primary text-primary-foreground hover:bg-primary/80 focus-visible:ring-ring inline-flex h-8 items-center gap-2 rounded-lg px-2 text-sm font-medium focus-visible:ring-2"
              >
                <Plus className="size-4" aria-hidden="true" />
                <span className="hidden md:inline">Add New Property</span>
              </Link>
            )}
          </div>
        </div>
        {user ? (
          <AccountMenu
            user={user}
            displayName={displayName}
            compact={isListing}
            menuClassName={isListing ? listingMenuClassName : undefined}
          />
        ) : (
          <Button nativeButton={false} render={<Link href="/login" />}>
            Log in
          </Button>
        )}
      </nav>
    </header>
  );
}

function ListingFavoriteCount() {
  const { data } = useFavorites();
  return data && <span data-slot="favorite-count">{data.length}</span>;
}
