"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { ArrowLeft } from "lucide-react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { useForm } from "react-hook-form";
import { toast } from "sonner";
import type { z } from "zod";
import Header from "@/components/Header";
import { Button } from "@/components/ui/button";
import { Form } from "@/components/ui/form";
import PropertyPhotoPicker from "@/features/properties/components/property-photo-picker";
import { useCreatePropertyMutation } from "@/features/properties/mutations";
import {
  createPropertyFormSchema,
  type CreatePropertyFormData,
} from "@/features/properties/schema";
import { PropertyTypeEnum } from "@/lib/constants";
import styles from "../manager.module.css";
import NewPropertyPreview from "./new-property-preview";
import PropertyAddressFields from "./property-address-fields";
import PropertyBasicsFields from "./property-basics-fields";
import PropertyDetailsFields from "./property-details-fields";
import {
  initialPropertyStep,
  PropertyFormProgress,
  PropertyFormSection,
} from "./property-form-steps";

const propertiesPath = "/managers/properties";

export default function NewProperty() {
  const router = useRouter();
  const createProperty = useCreatePropertyMutation();
  const [currentStep, setCurrentStep] = useState<string>(initialPropertyStep);
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [photos, setPhotos] = useState<File[]>([]);
  const form = useForm<
    z.input<typeof createPropertyFormSchema>,
    unknown,
    CreatePropertyFormData
  >({
    resolver: zodResolver(createPropertyFormSchema),
    defaultValues: {
      propertyType: PropertyTypeEnum.Apartment,
      amenities: [],
      highlights: [],
      name: "",
      description: "",
      pricePerMonth: 1000,
      sixMonthRent: "",
      twelveMonthRent: "",
      securityDeposit: 500,
      applicationFee: 100,
      isPetsAllowed: true,
      isParkingIncluded: true,
      beds: 1,
      baths: 1,
      squareFeet: 1000,
      address: "",
      city: "",
      state: "",
      country: "",
      postalCode: "",
    },
  });

  async function handleCreate(data: CreatePropertyFormData) {
    setSubmitError(null);

    try {
      await createProperty.mutateAsync({ data, photos });
      toast.success("Property created.");
      router.push(propertiesPath);
    } catch (error) {
      setSubmitError(
        error instanceof Error
          ? error.message
          : "Unable to confirm the submission.",
      );
    }
  }

  return (
    <div>
      <div className={styles.formIntro}>
        <Header
          title="Add a new property"
          subtitle="Create a listing with the details renters need to find their next home."
        />
        <Link href={propertiesPath} className={styles.outlineAction}>
          <ArrowLeft size={15} aria-hidden="true" /> Back to properties
        </Link>
      </div>

      <PropertyFormProgress
        currentStep={currentStep}
        onStepChange={setCurrentStep}
      />

      <div className={styles.formLayout}>
        <Form {...form}>
          <form
            noValidate
            className={styles.formSections}
            onSubmit={form.handleSubmit(handleCreate)}
            onFocusCapture={(event) => {
              const section = event.target.closest("section[id]");
              if (section?.id) setCurrentStep(section.id);
            }}
          >
            <PropertyFormSection index={0}>
              <PropertyBasicsFields />
            </PropertyFormSection>

            <PropertyFormSection index={1}>
              <PropertyDetailsFields />
            </PropertyFormSection>

            <PropertyFormSection index={2}>
              <PropertyAddressFields />
            </PropertyFormSection>

            <PropertyFormSection index={3}>
              <PropertyPhotoPicker photos={photos} onChange={setPhotos} />
            </PropertyFormSection>

            <PropertyFormSection index={4}>
              {submitError && (
                <p
                  role="alert"
                  className="rounded-sm border border-red-200 bg-red-50 p-3 text-sm text-red-800"
                >
                  {submitError}
                </p>
              )}
              <div className={styles.formActions}>
                <Link href={propertiesPath} className={styles.outlineAction}>
                  Cancel
                </Link>
                <Button type="submit" disabled={form.formState.isSubmitting}>
                  {form.formState.isSubmitting
                    ? "Creating…"
                    : "Create property"}
                </Button>
              </div>
            </PropertyFormSection>
          </form>
        </Form>

        <NewPropertyPreview control={form.control} />
      </div>
    </div>
  );
}
