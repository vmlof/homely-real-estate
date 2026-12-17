import { CustomFormField } from "@/components/FormField";
import Link from "next/link";
import { Check } from "lucide-react";
import { PhoneNumberInput } from "@/components/phone-number-input";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { ApplicationFormData, applicationSchema } from "@/lib/schemas";
import { useCreateApplicationMutation } from "@/features/applications/mutations";
import { zodResolver } from "@hookform/resolvers/zod";
import { useId, useState } from "react";
import { useForm, useWatch } from "react-hook-form";
import type { Property } from "@/types";
import { getLeaseOffers, type LeaseOffer } from "../../lease-offers";
import LeaseCosts from "./LeaseCosts";
import LeaseTermSelect from "./LeaseTermSelect";
import styles from "./listing.module.css";

interface ApplicationModalProps {
  property: Property;
  onClose: () => void;
  initialSelection?: {
    term?: LeaseOffer["months"];
    moveInDate: string;
  };
}

export default function ApplicationModal({
  onClose,
  property,
  initialSelection,
}: ApplicationModalProps) {
  const submitApplication = useCreateApplicationMutation();
  const phoneId = useId();
  const [submittedId, setSubmittedId] = useState<number>();
  const offers = getLeaseOffers(property);

  const form = useForm<ApplicationFormData>({
    resolver: zodResolver(applicationSchema),
    defaultValues: {
      name: "",
      email: "",
      phoneNumber: "",
      message: "",
      preferredMoveInDate: initialSelection?.moveInDate ?? "",
      requestedLeaseMonths: initialSelection?.term ?? offers[0]?.months,
    },
  });
  const selectedTerm = useWatch({
    control: form.control,
    name: "requestedLeaseMonths",
  });
  const offer = offers.find(({ months }) => months === selectedTerm);

  const onSubmit = async (data: ApplicationFormData) => {
    form.clearErrors("root");

    try {
      const result = await submitApplication({
        ...data,
        propertyId: property.id,
        requestedLeaseMonths: offer?.months,
      });
      setSubmittedId(result.id);
    } catch (error) {
      form.setError("root", {
        message:
          error instanceof Error
            ? error.message
            : "Unable to confirm submission. Please check your applications.",
      });
    }
  };

  return (
    <Dialog
      open
      onOpenChange={(open) => {
        if (!open && !form.formState.isSubmitting) onClose();
      }}
    >
      <DialogContent className={styles.application}>
        <DialogHeader className={styles.applicationHeader}>
          <DialogTitle>Rental Application</DialogTitle>
          <DialogDescription>
            {[
              property.name,
              [property.location.address, property.location.city]
                .filter(Boolean)
                .join(", "),
            ]
              .filter(Boolean)
              .join(" · ")}
          </DialogDescription>
        </DialogHeader>
        {submittedId !== undefined ? (
          <div className={styles.applicationSuccess} role="status">
            <span className={styles.successMark}>
              <Check size={17} aria-hidden />
            </span>
            <div>
              <h3>Application Submitted</h3>
              <p>
                Your rental application for <strong>{property.name}</strong> has
                been received.
              </p>
            </div>
            <p className={styles.quote}>
              Application reference <strong>{submittedId}</strong>
            </p>
            <Link href="/tenants/applications" className={styles.primary}>
              View My Applications
            </Link>
          </div>
        ) : (
          <Form {...form}>
            <form
              onSubmit={form.handleSubmit(onSubmit)}
              className={styles.applicationForm}
            >
              <LeaseCosts property={property} offer={offer} compact />
              {initialSelection ? (
                initialSelection.moveInDate && (
                  <p>
                    Preferred move-in date{" "}
                    <time dateTime={initialSelection.moveInDate}>
                      {initialSelection.moveInDate}
                    </time>
                  </p>
                )
              ) : (
                <>
                  <CustomFormField
                    name="preferredMoveInDate"
                    label="Preferred move-in date (optional)"
                    type="date"
                  />
                  <LeaseTermSelect
                    offers={offers}
                    selected={offer?.months}
                    onChange={(months) =>
                      form.setValue("requestedLeaseMonths", months)
                    }
                  />
                </>
              )}
              <div className={styles.contactFields}>
                <CustomFormField
                  name="name"
                  label="Full Legal Name"
                  type="text"
                />
                <CustomFormField
                  name="email"
                  label="Email Address"
                  type="email"
                />
              </div>
              <FormField
                control={form.control}
                name="phoneNumber"
                render={({ field, fieldState }) => (
                  <FormItem>
                    <FormLabel htmlFor={phoneId}>Phone Number</FormLabel>
                    <FormControl>
                      <PhoneNumberInput
                        id={phoneId}
                        value={field.value || undefined}
                        onChange={(value) => field.onChange(value ?? "")}
                        onBlur={field.onBlur}
                        inputRef={field.ref}
                        aria-invalid={fieldState.invalid}
                        aria-describedby={
                          fieldState.invalid ? `${phoneId}-error` : undefined
                        }
                        required
                      />
                    </FormControl>
                    <FormMessage id={`${phoneId}-error`} />
                  </FormItem>
                )}
              />
              <CustomFormField
                name="message"
                label="Message (Optional)"
                type="textarea"
                placeholder="For example, tell us if your move-in date is flexible."
              />
              {form.formState.errors.root?.message && (
                <p role="alert" className="text-sm text-red-700">
                  {form.formState.errors.root.message}
                </p>
              )}

              <div className={styles.modalFooter}>
                <button
                  type="button"
                  className={styles.outline}
                  disabled={form.formState.isSubmitting}
                  onClick={onClose}
                >
                  Cancel
                </button>
                <Button
                  type="submit"
                  disabled={form.formState.isSubmitting}
                  className={styles.primary}
                >
                  {form.formState.isSubmitting
                    ? "Submitting…"
                    : "Submit Application"}
                </Button>
              </div>
            </form>
          </Form>
        )}
      </DialogContent>
    </Dialog>
  );
}
