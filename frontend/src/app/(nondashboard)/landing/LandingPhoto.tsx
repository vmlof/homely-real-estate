import styles from "./landing.module.css";

const photoWidths = {
  hero: [900, 1800, 2400],
  "about-interior": [768, 1536],
  "about-living-room": [640, 1280],
  "horizon-house": [768, 1536, 2880],
  "garden-residence": [640, 1280],
  "villa-serena": [640, 1280],
};

type LandingPhotoProps = {
  name: keyof typeof photoWidths;
  alt: string;
  sizes: string;
  priority?: boolean;
};

export default function LandingPhoto({
  name,
  alt,
  sizes,
  priority = false,
}: LandingPhotoProps) {
  const [smallestWidth, ...largerWidths] = photoWidths[name];
  const base = `/landing/editorial/${name}`;
  const srcSet = [smallestWidth, ...largerWidths]
    .map((width) => `${base}-${width}.webp ${width}w`)
    .join(", ");

  return (
    // eslint-disable-next-line @next/next/no-img-element
    <img
      className={styles.photo}
      src={`${base}-${smallestWidth}.webp`}
      srcSet={srcSet}
      sizes={sizes}
      alt={alt}
      loading={priority ? "eager" : "lazy"}
      fetchPriority={priority ? "high" : undefined}
    />
  );
}
