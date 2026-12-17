import Image from "next/image";
import { useEffect, useRef } from "react";
import styles from "./listing.module.css";

interface ThumbnailsProps {
  photos: string[];
  activeIndex: number;
  source: (photo: string) => string;
  selectPhoto: (photo: string) => void;
  markFailed: (photo: string) => void;
}

export default function GalleryThumbnails({
  photos,
  activeIndex,
  source,
  selectPhoto,
  markFailed,
}: ThumbnailsProps) {
  const thumbList = useRef<HTMLUListElement>(null);

  useEffect(() => {
    const list = thumbList.current;
    const selected = list?.children[activeIndex] as HTMLElement | undefined;
    if (!list || !selected) return;

    const item = selected.getBoundingClientRect();
    const strip = list.getBoundingClientRect();
    if (item.left < strip.left || item.right > strip.right) {
      list.scrollLeft += item.left - strip.left;
    }
  }, [activeIndex]);

  if (photos.length <= 1) return null;

  return (
    <>
      <p className="sr-only" aria-live="polite">
        Photo {activeIndex + 1} of {photos.length}
      </p>
      <ul className={styles.thumbs} aria-label="Choose a photo" ref={thumbList}>
        {photos.map((photo, index) => (
          <li key={photo}>
            <button
              type="button"
              aria-label={`Show photo ${index + 1}`}
              aria-pressed={index === activeIndex}
              onClick={() => selectPhoto(photo)}
            >
              <Image
                src={source(photo)}
                alt=""
                fill
                sizes="96px"
                unoptimized={/^https?:\/\//i.test(source(photo))}
                onError={() => markFailed(photo)}
              />
            </button>
          </li>
        ))}
      </ul>
    </>
  );
}
