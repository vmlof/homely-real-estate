import type { Metadata } from "next";
import Link from "next/link";
import { ArrowDownRight, ArrowUpRight } from "lucide-react";
import { roleHome } from "@/lib/navigation";
import { getSession } from "@/lib/session";
import LandingHeader, { Wordmark } from "./LandingHeader";
import LandingHomeCollection from "./landing-home-collection";
import LandingRentalGuide from "./landing-rental-guide";
import LandingPhoto from "./LandingPhoto";
import LocationSearch from "./LocationSearch";
import styles from "./landing.module.css";

export const metadata: Metadata = {
  title: "A place to call your own",
  description:
    "Explore rental homes and find a place that fits the way you live.",
};

export default async function LandingPage() {
  const session = await getSession();
  const user = session?.user ?? null;
  const accountHref = user ? roleHome[user.role] : "/login";
  const accountLabel = user ? "Go to dashboard" : "Log in";

  return (
    <div className={styles.landing} id="home">
      <a href="#main-content" className={styles.skipLink}>
        Skip to content
      </a>
      <div className={styles.page}>
        <LandingHeader user={user} />

        <main id="main-content" tabIndex={-1}>
          <section className={styles.hero} aria-labelledby="hero-title">
            <div className={styles.heroCopy}>
              <p className={styles.eyebrow}>
                <span className={styles.eyebrowDot} />A more thoughtful way to
                find home
              </p>
              <h1 id="hero-title">
                Find your place.
                <br />
                Make it <em>home.</em>
              </h1>
              <div className={styles.heroBottom}>
                <p>
                  Explore rental homes and find a place that fits the way you
                  live.
                </p>
                <a
                  className={styles.circleLink}
                  href="#homes"
                  aria-label="Explore homes"
                >
                  <ArrowDownRight size={22} />
                </a>
              </div>
            </div>
            <div className={styles.heroImage}>
              <LandingPhoto
                name="hero"
                alt="Bright bedroom with a view through tall glass doors"
                priority
                sizes="(max-width: 520px) 510px, (max-width: 800px) 660px, 840px"
              />
            </div>
          </section>

          <section
            className={styles.searchStrip}
            id="search"
            aria-label="Find a home"
          >
            <p className={styles.searchIntro}>A more personal search.</p>
            <LocationSearch />
          </section>

          <section
            className={`${styles.about} ${styles.sectionPad}`}
            id="about"
          >
            <div className={styles.aboutHeading}>
              <h2>
                More than finding
                <br />a house.{" "}
                <span>
                  Finding
                  <br />
                  your place.
                </span>
              </h2>
              <div className={styles.aboutAside}>
                <p>
                  Every address holds a possibility. Explore homes, get to know
                  the neighborhood, and find a place that feels like yours.
                </p>
                <a className={styles.textLink} href="#rental-guide">
                  Read the rental guide <ArrowUpRight size={16} />
                </a>
              </div>
            </div>
            <div className={styles.aboutGallery}>
              <div className={styles.galleryMain}>
                <LandingPhoto
                  name="about-interior"
                  alt="Contemporary home with a wood and glass façade"
                  sizes="(max-width: 520px) 465px, (max-width: 800px) 570px, 735px"
                />
              </div>
              <div className={styles.gallerySmall}>
                <LandingPhoto
                  name="about-living-room"
                  alt="Living room with natural materials and soft light"
                  sizes="(max-width: 520px) 43vw, (max-width: 800px) 375px, 505px"
                />
              </div>
              <div className={styles.galleryNote}>
                <span>Room to be yourself.</span>
              </div>
            </div>
          </section>

          <LandingHomeCollection />

          <LandingRentalGuide />

          <section className={styles.editorial}>
            <LandingPhoto
              name="horizon-house"
              alt=""
              sizes="(max-width: 520px) 620px, (max-width: 1488px) max(100vw, 780px), 1440px"
            />
            <div className={styles.editorialOverlay} />
            <div className={styles.editorialContent}>
              <h2>
                Your next chapter
                <br />
                starts <em>at home.</em>
              </h2>
              <a href="#search" className={styles.lightButton}>
                Let’s find your place <ArrowUpRight size={17} />
              </a>
            </div>
          </section>
        </main>

        <footer className={styles.siteFooter} id="explore">
          <div className={styles.footerTop}>
            <div className={styles.footerBrand}>
              <Wordmark />
              <p>Find a rental that feels like home.</p>
            </div>
            <nav className={styles.footerLinks} aria-label="Explore">
              <h2>Explore</h2>
              <a href="#about">About Homely</a>
              <Link href="/search">Find a rental</Link>
              <a href="#rental-guide">Rental guide</a>
            </nav>
            <nav className={styles.footerLinks} aria-label="Account">
              <h2>Account</h2>
              <Link href={accountHref}>{accountLabel}</Link>
              {!user && <Link href="/register">Create an account</Link>}
            </nav>
            <div className={styles.footerCta}>
              <Link href="/search">
                Find your next home <ArrowUpRight size={16} />
              </Link>
            </div>
          </div>
          <div className={styles.footerWord} aria-hidden="true">
            homely
          </div>
          <div className={styles.footerBottom}>© 2026 Homely</div>
        </footer>
      </div>
    </div>
  );
}
