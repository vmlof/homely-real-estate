"use client";

import { Dialog as DialogPrimitive } from "@base-ui/react/dialog";
import { ArrowLeft, ArrowRight, Grid2X2, X } from "lucide-react";
import Image from "next/image";
import { useState } from "react";
import { Dialog, DialogContent, DialogTitle } from "@/components/ui/dialog";
import { managerHouseImage } from "@/features/manager/presentation";
import GalleryThumbnails from "./gallery-thumbnails";
import styles from "./listing.module.css";

const placeholder = managerHouseImage;

interface ImagePreviewsProps {
  images: string[];
  propertyName: string;
}

export default function ImagePreviews({
  images,
  propertyName,
}: ImagePreviewsProps) {
  const photos = [
    ...new Set(
      images.filter(
        (url) => /^https?:\/\//i.test(url) || /^\/(?!\/)/.test(url),
      ),
    ),
  ];
  const [failed, setFailed] = useState<string[]>([]);
  const [selection, setSelection] = useState<string>();
  const active =
    selection && photos.includes(selection) ? selection : photos[0];
  const activeIndex = photos.indexOf(active);

  function move(step: number) {
    if (photos.length > 1) {
      setSelection(
        photos[(activeIndex + step + photos.length) % photos.length],
      );
    }
  }

  function source(photo: string) {
    return failed.includes(photo) ? placeholder : photo;
  }

  function markFailed(photo: string) {
    setFailed((items) => (items.includes(photo) ? items : [...items, photo]));
  }

  return (
    <Dialog>
      <section
        className={styles.gallery}
        aria-label="Property photos"
        data-count={Math.min(photos.length, 5)}
      >
        {photos.length ? (
          <>
            {photos.slice(0, 5).map((photo, index) => (
              <DialogPrimitive.Trigger
                key={photo}
                className={styles.galleryTile}
                aria-label={`Enlarge photo ${index + 1}`}
                onClick={() => setSelection(photo)}
              >
                <Image
                  src={source(photo)}
                  alt=""
                  fill
                  sizes={
                    index === 0
                      ? "(max-width: 767px) 100vw, 50vw"
                      : "(max-width: 767px) 50vw, 25vw"
                  }
                  priority={index === 0}
                  unoptimized={/^https?:\/\//i.test(photo)}
                  onError={() => markFailed(photo)}
                />
              </DialogPrimitive.Trigger>
            ))}
            <DialogPrimitive.Trigger
              className={`${styles.outline} ${styles.allPhotos}`}
              onClick={() => setSelection(photos[0])}
            >
              <Grid2X2 size={14} aria-hidden /> Show all photos ({photos.length}
              )
            </DialogPrimitive.Trigger>
          </>
        ) : (
          <div className={styles.galleryTile}>
            <Image src={placeholder} alt="" fill sizes="100vw" />
            <span className="sr-only">No property photos available</span>
          </div>
        )}
      </section>

      {active && (
        <DialogContent
          className={styles.lightbox}
          showCloseButton={false}
          onKeyDown={(event) => {
            if (event.key === "ArrowLeft" || event.key === "ArrowRight") {
              event.preventDefault();
              move(event.key === "ArrowLeft" ? -1 : 1);
            }
          }}
        >
          <header className={styles.lightboxHeader}>
            <DialogTitle className="sr-only">{propertyName} photos</DialogTitle>
            <div className={styles.lightboxCounter}>
              <strong>
                {activeIndex + 1} / {photos.length}
              </strong>
              <span aria-hidden>|</span>
              {propertyName}
            </div>
            <DialogPrimitive.Close className={styles.lightboxClose}>
              Close <X size={13} aria-hidden />
            </DialogPrimitive.Close>
          </header>
          <div className={styles.lightboxPhoto}>
            <Image
              src={source(active)}
              alt={`${propertyName}, photo ${activeIndex + 1}`}
              fill
              sizes="(max-width: 900px) 100vw, 850px"
              unoptimized={/^https?:\/\//i.test(active)}
              onError={() => markFailed(active)}
            />
            {photos.length > 1 && (
              <>
                <button
                  type="button"
                  aria-label="Previous photo"
                  className={`${styles.galleryArrow} ${styles.prev}`}
                  onClick={() => move(-1)}
                >
                  <ArrowLeft size={15} aria-hidden />
                </button>
                <button
                  type="button"
                  aria-label="Next photo"
                  className={`${styles.galleryArrow} ${styles.next}`}
                  onClick={() => move(1)}
                >
                  <ArrowRight size={15} aria-hidden />
                </button>
              </>
            )}
          </div>
          <GalleryThumbnails
            photos={photos}
            activeIndex={activeIndex}
            source={source}
            selectPhoto={setSelection}
            markFailed={markFailed}
          />
        </DialogContent>
      )}
    </Dialog>
  );
}
