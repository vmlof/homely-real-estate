import { Mail, Phone } from "lucide-react";
import styles from "@/app/(dashboard)/managers/manager.module.css";
import type { TenantApplication } from "../schema";

interface ApplicationContactProps {
  contact: TenantApplication["manager"];
  label: string;
}

export default function ApplicationContact({
  contact,
  label,
}: ApplicationContactProps) {
  const { name, phoneNumber, email } = contact;

  const initials = name
    .trim()
    .split(/\s+/)
    .slice(0, 2)
    .map((part) => Array.from(part)[0] ?? "")
    .join("")
    .toUpperCase();
  const phone = phoneNumber.replace(/[^+\d]/g, "");

  return (
    <div className={styles.applicationContact}>
      <p className="text-muted-foreground font-semibold">{label}</p>
      <div className={styles.applicant}>
        <span className={styles.applicantAvatar} aria-hidden="true">
          {initials}
        </span>
        <strong>{name}</strong>
      </div>
      {email && (
        <a href={`mailto:${email}`} className={styles.contactLink}>
          <Mail size={14} aria-hidden="true" /> <span>{email}</span>
        </a>
      )}
      {phone && (
        <a href={`tel:${phone}`} className={styles.contactLink}>
          <Phone size={14} aria-hidden="true" /> <span>{phoneNumber}</span>
        </a>
      )}
    </div>
  );
}
