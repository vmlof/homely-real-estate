"use client";

import Image from "next/image";
import { useState } from "react";
import { managerHouseImage } from "@/features/manager/presentation";

interface ThumbnailProps {
  src?: string;
  fallback?: string;
  eager?: boolean;
  sizes?: string;
}

export default function PropertyThumbnail({
  src,
  fallback = managerHouseImage,
  eager = false,
  sizes = "76px",
}: ThumbnailProps) {
  const [failedSrc, setFailedSrc] = useState<string>();
  const isRemote = Boolean(src && /^https?:\/\//i.test(src));
  const isLocal = Boolean(src?.startsWith("/") && !src.startsWith("//"));
  const photo = src && src !== failedSrc && (isRemote || isLocal) ? src : null;

  return (
    <Image
      src={photo ?? fallback}
      alt=""
      fill
      sizes={sizes}
      className="rounded-sm object-cover"
      loading={eager ? "eager" : "lazy"}
      unoptimized={Boolean(photo && isRemote)}
      onError={photo ? () => setFailedSrc(photo) : undefined}
    />
  );
}
