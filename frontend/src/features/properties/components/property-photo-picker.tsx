"use client";

import { Upload, X } from "lucide-react";
import { useEffect, useRef, useState } from "react";
import styles from "@/app/(dashboard)/managers/manager.module.css";
import { Button } from "@/components/ui/button";
import {
  maxPropertyPhotoMiB,
  maxPropertyPhotos,
  propertyPhotoSchema,
  propertyPhotoTypes,
} from "../photos";

function photoKey(file: File) {
  return JSON.stringify([file.name, file.size, file.lastModified]);
}

function PhotoPreview({ file }: { file: File }) {
  const image = useRef<HTMLImageElement>(null);

  useEffect(() => {
    const element = image.current;
    if (!element) return;

    const url = URL.createObjectURL(file);
    element.src = url;
    return () => {
      element.removeAttribute("src");
      URL.revokeObjectURL(url);
    };
  }, [file]);

  // eslint-disable-next-line @next/next/no-img-element
  return <img ref={image} alt={file.name} width={120} height={90} />;
}

export default function PropertyPhotoPicker({
  photos,
  onChange,
}: {
  photos: File[];
  onChange: (files: File[]) => void;
}) {
  const [isDragging, setIsDragging] = useState(false);
  const [notice, setNotice] = useState("");

  function addPhotos(files: FileList) {
    const unique = new Map(photos.map((file) => [photoKey(file), file]));
    const messages = new Set<string>();
    for (const file of Array.from(files)) {
      const photo = propertyPhotoSchema.safeParse(file);
      if (!photo.success) {
        messages.add(photo.error.issues[0].message);
        continue;
      }

      const key = photoKey(file);
      if (!unique.has(key)) unique.set(key, file);
    }

    onChange(Array.from(unique.values()).slice(0, maxPropertyPhotos));
    if (unique.size > maxPropertyPhotos) {
      messages.add(`Choose up to ${maxPropertyPhotos} photos.`);
    }
    setNotice(Array.from(messages).join(" "));
  }

  return (
    <div className={styles.photoPicker}>
      <label
        className={styles.photoDropzone}
        data-dragging={isDragging || undefined}
        onDragOver={(event) => {
          if (!event.dataTransfer.types.includes("Files")) return;
          event.preventDefault();
          event.dataTransfer.dropEffect = "copy";
          setIsDragging(true);
        }}
        onDragLeave={(event) => {
          if (
            !event.currentTarget.contains(event.relatedTarget as Node | null)
          ) {
            setIsDragging(false);
          }
        }}
        onDrop={(event) => {
          event.preventDefault();
          setIsDragging(false);
          if (event.dataTransfer.files.length > 0)
            addPhotos(event.dataTransfer.files);
        }}
      >
        <Upload size={21} aria-hidden="true" />
        <strong>Choose photos or drag them here</strong>
        <span>JPG or PNG · Up to {maxPropertyPhotos} images · {maxPropertyPhotoMiB} MiB each</span>
        <input
          className="sr-only"
          type="file"
          accept={propertyPhotoTypes.join(",")}
          multiple
          onChange={(event) => {
            if (event.currentTarget.files?.length)
              addPhotos(event.currentTarget.files);
            event.currentTarget.value = "";
          }}
        />
      </label>
      {photos.length > 0 && (
        <ul aria-label="Selected photos" className={styles.photoPreviews}>
          {photos.map((file) => (
            <li key={photoKey(file)}>
              <PhotoPreview file={file} />
              <Button
                type="button"
                size="icon-sm"
                variant="outline"
                aria-label={`Remove ${file.name}`}
                onClick={() => {
                  onChange(photos.filter((photo) => photo !== file));
                  setNotice("");
                }}
              >
                <X aria-hidden="true" />
              </Button>
            </li>
          ))}
        </ul>
      )}
      <p className="text-muted-foreground text-xs" role="status">
        {photos.length
          ? `${photos.length} of ${maxPropertyPhotos} photos added`
          : "No photos added yet"}
      </p>
      {notice && (
        <p className="text-destructive text-xs" role="alert">
          {notice}
        </p>
      )}
    </div>
  );
}
