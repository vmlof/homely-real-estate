"use client";

import Link from "next/link";
import { usePathname, useSearchParams } from "next/navigation";
import { useEffect, useRef, type ReactNode } from "react";
import styles from "./auth.module.css";

export function AuthPanel({ children }: { children: ReactNode }) {
  const pathname = usePathname();
  const returnTo = useSearchParams().get("returnTo");
  const isLogin = pathname === "/login";
  const heading = useRef<HTMLHeadingElement>(null);
  const previousPath = useRef(pathname);

  useEffect(() => {
    if (previousPath.current !== pathname) {
      previousPath.current = pathname;
      heading.current?.focus();
    }
  }, [pathname]);

  const loginHref = {
    pathname: "/login",
    query: returnTo ? { returnTo } : undefined,
  };
  const registerHref = {
    pathname: "/register",
    query: returnTo ? { returnTo } : undefined,
  };

  return (
    <>
      <header key={`heading-${pathname}`} className={styles.panelHeading}>
        <h1 className={styles.title} ref={heading} tabIndex={-1}>
          {isLogin ? "Welcome back." : "Find your place."}
        </h1>
        <p className={styles.description}>
          {isLogin
            ? "Log in to pick up where your home search left off."
            : "Create an account to make your home search your own."}
        </p>
      </header>

      <nav
        className={styles.modeSwitch}
        data-mode={isLogin ? "login" : "register"}
        aria-label="Account access"
      >
        <Link
          href={loginHref}
          scroll={false}
          aria-current={isLogin ? "page" : undefined}
        >
          Log in
        </Link>
        <Link
          href={registerHref}
          scroll={false}
          aria-current={!isLogin ? "page" : undefined}
        >
          Create account
        </Link>
      </nav>

      <div key={pathname} className={styles.formContent}>
        {children}
        <p className={styles.switchPrompt}>
          {isLogin ? "New to Homely?" : "Already have an account?"}{" "}
          <Link href={isLogin ? registerHref : loginHref} scroll={false}>
            {isLogin ? "Create an account" : "Log in"}
          </Link>
        </p>
      </div>
    </>
  );
}
