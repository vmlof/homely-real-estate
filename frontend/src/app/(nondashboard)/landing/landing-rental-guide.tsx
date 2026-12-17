import styles from "./landing.module.css";

const rentalGuide = [
  {
    title: "Set your budget",
    description: "Consider rent, utilities, transport, and recurring fees.",
  },
  {
    title: "Get to know the area",
    description:
      "Check your commute and visit the neighborhood at different times of day.",
  },
  {
    title: "Make the most of a viewing",
    description:
      "Look at the light, storage, water pressure, and condition of the space.",
  },
  {
    title: "Keep track of your favorites",
    description: "Save the homes you like so you can compare them later.",
  },
];

export default function LandingRentalGuide() {
  return (
    <section
      className={`${styles.services} ${styles.sectionPad}`}
      id="rental-guide"
    >
      <p className={styles.sectionKicker}>Rental guide</p>
      <div className={styles.servicesTop}>
        <h2>
          A better beginning
          <br />
          starts with <em>a plan.</em>
        </h2>
        <p>
          A few things to keep in mind from your first search to your next
          viewing.
        </p>
      </div>
      <ul className={styles.servicesList}>
        {rentalGuide.map(({ title, description }) => (
          <li className={styles.serviceRow} key={title}>
            <h3>{title}</h3>
            <p>{description}</p>
          </li>
        ))}
      </ul>
    </section>
  );
}
