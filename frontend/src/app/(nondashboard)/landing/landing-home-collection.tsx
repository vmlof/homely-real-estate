import { ArrowRight, ArrowUpRight } from "lucide-react";
import Link from "next/link";
import LandingPhoto from "./LandingPhoto";
import styles from "./landing.module.css";

const homes = [
  {
    name: "Horizon House",
    location: "Beverly Hills · California",
    photo: "horizon-house",
  },
  {
    name: "Garden Residence",
    location: "Malibu · California",
    photo: "garden-residence",
  },
  {
    name: "Villa Serena",
    location: "Newport Beach · California",
    photo: "villa-serena",
  },
] as const;

export default function LandingHomeCollection() {
  return (
    <section className={`${styles.properties} ${styles.sectionPad}`} id="homes">
      <div className={styles.sectionHeading}>
        <div>
          <p className={styles.sectionKicker}>The Homely collection</p>
          <h2>
            Spaces that
            <br />
            <em>speak to you.</em>
          </h2>
        </div>
        <Link className={styles.textLink} href="/search">
          Explore rentals <ArrowUpRight size={16} />
        </Link>
      </div>
      <p className={styles.collectionNote}>
        Illustrative homes for rental inspiration.
      </p>
      <div className={styles.propertyGrid}>
        {homes.map((home) => (
          <article className={styles.propertyCard} key={home.name}>
            <a
              className={styles.propertyImage}
              href="#search"
              aria-label={`Search rentals — ${home.name}`}
            >
              <LandingPhoto
                name={home.photo}
                alt=""
                sizes={
                  home.photo === "horizon-house"
                    ? "(max-width: 520px) 445px, (max-width: 800px) max(84vw, 575px), 570px"
                    : "465px"
                }
              />
              <span className={styles.propertyArrow} aria-hidden="true">
                <ArrowUpRight size={18} />
              </span>
            </a>
            <div className={styles.propertyInfo}>
              <h3>{home.name}</h3>
              <p>{home.location}</p>
            </div>
          </article>
        ))}
      </div>
      <div className={styles.propertyFoot}>
        <a href="#search">
          Search by city or neighborhood <ArrowRight size={15} />
        </a>
      </div>
    </section>
  );
}
