"use client";

import { useRef } from "react";
import Link from "next/link";
import { ArrowUpRight, Menu } from "lucide-react";
import { AccountMenu } from "@/components/account-menu";
import type { SessionUser } from "@/lib/navigation";
import styles from "./landing.module.css";

const sections = [
  { href: "#home", label: "Home" },
  { href: "#about", label: "About" },
  { href: "#homes", label: "Homes" },
  { href: "#rental-guide", label: "Rental guide" },
];

export function Wordmark() {
  return (
    <a href="#home" className={styles.wordmark} aria-label="Homely home">
      <span className={styles.wordmarkIcon} aria-hidden="true">
        H
      </span>
      <span>
        HOMELY
        <span className={styles.wordmarkSub}>A place to call your own</span>
      </span>
    </a>
  );
}

export default function LandingHeader({ user }: { user: SessionUser | null }) {
  const menu = useRef<HTMLDetailsElement>(null);
  const toggle = useRef<HTMLElement>(null);

  function closeMenu() {
    if (menu.current) menu.current.open = false;
    toggle.current?.focus();
  }

  return (
    <header className={styles.siteHeader}>
      <Wordmark />
      <nav className={styles.desktopNav} aria-label="Main navigation">
        {sections.map(({ href, label }) => (
          <a key={href} href={href}>
            {label}
          </a>
        ))}
      </nav>
      <div className={styles.headerActions}>
        {user ? (
          <AccountMenu user={user} displayName={null} />
        ) : (
          <div className={styles.desktopAccount}>
            <Link href="/login">Log in</Link>
            <Link className={styles.headerCta} href="/register">
              Register <ArrowUpRight size={15} />
            </Link>
          </div>
        )}
        <details
          className={styles.mobileMenu}
          ref={menu}
          onKeyDown={(event) => {
            if (event.key === "Escape" && menu.current?.open) closeMenu();
          }}
        >
          <summary ref={toggle} className={styles.menuToggle}>
            <span className="sr-only">Main navigation</span>
            <Menu size={21} aria-hidden="true" />
          </summary>
          <nav className={styles.mobileNav} aria-label="Main navigation">
            {sections.map(({ href, label }) => (
              <a key={href} href={href} onClick={closeMenu}>
                {label}
              </a>
            ))}
            {!user && (
              <>
                <Link href="/login" onClick={closeMenu}>
                  Log in
                </Link>
                <Link href="/register" onClick={closeMenu}>
                  Register
                </Link>
              </>
            )}
          </nav>
        </details>
      </div>
    </header>
  );
}
