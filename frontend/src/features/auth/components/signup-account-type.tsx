import { FieldError } from "@/components/ui/field";
import styles from "./auth.module.css";

enum RegistrationRole {
  Manager = 0,
  Tenant = 1,
}

export default function SignupAccountType({ errors }: { errors?: string[] }) {
  return (
    <fieldset
      className={styles.accountType}
      aria-invalid={!!errors?.length}
      aria-describedby={errors?.length ? "role-error" : undefined}
    >
      <legend>I’m looking to</legend>
      <div className={styles.accountOptions}>
        <label>
          <input
            type="radio"
            name="role"
            value={RegistrationRole.Tenant}
            defaultChecked
            required
          />
          Find a home
        </label>
        <label>
          <input type="radio" name="role" value={RegistrationRole.Manager} />
          List a property
        </label>
      </div>
      <FieldError
        id="role-error"
        errors={errors?.map((message) => ({ message }))}
      />
    </fieldset>
  );
}
