import Link from "next/link";
import { DM_Sans, Playfair_Display } from "next/font/google";
import { Suspense, type ReactNode } from "react";
import { AuthPanel } from "./auth-panel";
import styles from "./auth.module.css";

const dmSans = DM_Sans({
  subsets: ["latin"],
  variable: "--auth-sans",
});

const playfair = Playfair_Display({
  subsets: ["latin"],
  style: ["normal", "italic"],
  variable: "--auth-serif",
});

function HomeLink({ className }: { className: string }) {
  return (
    <Link
      href="/landing"
      aria-label="Homely home"
      className={`${styles.wordmark} ${className}`}
    >
      <span className={styles.monogram} aria-hidden="true">
        H
      </span>
      HOMELY
    </Link>
  );
}

export function AuthShell({ children }: { children: ReactNode }) {
  return (
    <main className={`${styles.shell} ${dmSans.variable} ${playfair.variable}`}>
      <aside className={styles.story} aria-label="About Homely">
        <HomeLink className={styles.storyBrand} />
        <div className={styles.storyCopy}>
          <p className={styles.storyTitle}>
            A place to call
            <br />
            <em>your own.</em>
          </p>
          <p>
            Come home to a more personal way of finding the place that fits your
            life.
          </p>
        </div>
      </aside>

      <section className={styles.authSide} aria-label="Account access">
        <HomeLink className={styles.mobileBrand} />
        <div className={styles.authWrap}>
          <Suspense>
            <AuthPanel>{children}</AuthPanel>
          </Suspense>
        </div>
      </section>
    </main>
  );
}
