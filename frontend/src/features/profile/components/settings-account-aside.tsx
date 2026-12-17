import { Shield, UserRound } from "lucide-react";
import { cn } from "cn";
import { Card } from "@/components/ui/card";
import styles from "@/app/(dashboard)/dashboard.module.css";
import settings from "./settings.module.css";

interface AccountAsideProps {
  accountType: string;
  managerLayout: boolean;
}

export default function SettingsAccountAside({
  accountType,
  managerLayout,
}: AccountAsideProps) {
  return (
    <aside className={settings.aside} aria-label="Account information">
      {managerLayout && (
        <Card className={settings.asideCard}>
          <h2 className={settings.asideTitle}>
            <span className={cn(styles.panelIcon, settings.icon)}>
              <Shield size={16} aria-hidden="true" />
            </span>
            Account security
          </h2>
          <p className={settings.asideCopy}>
            Use a strong, unique password for your Homely account.
          </p>
          <p id="manager-password-help" className={settings.passwordHelp}>
            Select Edit profile to change your password.
          </p>
        </Card>
      )}
      <Card className={cn("gap-4 p-5", managerLayout && settings.asideCard)}>
        <h2
          className={cn(
            "flex items-center gap-3 font-semibold",
            managerLayout && settings.asideTitle,
          )}
        >
          <span className={cn(styles.panelIcon, settings.icon)}>
            <UserRound size={16} aria-hidden="true" />
          </span>
          {managerLayout ? "Manager profile" : "Account details"}
        </h2>
        {managerLayout && (
          <p className={settings.asideCopy}>
            Keep your contact details up to date.
          </p>
        )}
        <dl
          className={cn(
            "flex flex-wrap justify-between gap-2 border-t pt-3 text-sm",
            managerLayout && settings.profileDetails,
          )}
        >
          <dt className="text-muted-foreground">Account type</dt>
          <dd className="font-medium">{accountType}</dd>
        </dl>
      </Card>
    </aside>
  );
}
