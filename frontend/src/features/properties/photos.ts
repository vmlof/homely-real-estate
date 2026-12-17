import { z } from "zod";

export const maxPropertyPhotos = 7;
export const maxPropertyPhotoMiB = 5;
export const propertyPhotoTypes = ["image/jpeg", "image/png"];

export const propertyPhotoSchema = z.file()
  .min(1, "Choose a photo that is not empty.")
  .max(maxPropertyPhotoMiB * 1024 * 1024, `Each photo must be ${maxPropertyPhotoMiB} MiB or smaller.`)
  .mime(propertyPhotoTypes, "Choose JPG or PNG files.");

export const propertyPhotosSchema = z.array(propertyPhotoSchema)
  .max(maxPropertyPhotos, `Choose up to ${maxPropertyPhotos} photos.`);
