"use client";

import { ArrowLeft, ArrowRight } from "lucide-react";
import Link from "next/link";
import { useState, useSyncExternalStore } from "react";
import styles from "@/app/(dashboard)/tenants/favorites/favorites.module.css";
import {
  calculateExpenses,
  expenseCurrency,
  type ExpenseInputs,
} from "@/features/expenses/expense-estimate";
import {
  parseSavedExpenses,
  readSavedExpenses,
  saveEstimatedExpenses,
  subscribeToSavedExpenses,
} from "@/features/expenses/expense-storage";
import ApplicationModal from "@/features/properties/components/details/ApplicationModal";
import { compareFavorites } from "../compare";
import { useToggleFavoriteMutation } from "../mutations";
import { useFavorites } from "../queries";
import CompareExpenseEstimator from "./compare-expense-estimator";
import FavoritesComparisonTable from "./favorites-comparison-table";
import comparisonStyles from "./favorites-comparison.module.css";

const limit = 4;
const minimum = 2;
const serverExpenses = () => null;

interface FavoritesCompareViewProps {
  accountId: string;
  today: string;
  currentMonthlyRent?: number;
}

export default function FavoritesCompareView({
  accountId,
  today,
  currentMonthlyRent,
}: FavoritesCompareViewProps) {
  const favoritesQuery = useFavorites();
  const {
    toggle,
    isPending: isRemoving,
    isError: removalFailed,
  } = useToggleFavoriteMutation();
  const savedExpenses = useSyncExternalStore(
    subscribeToSavedExpenses,
    () => readSavedExpenses(accountId),
    serverExpenses,
  );
  const [draft, setDraft] = useState<ExpenseInputs>();
  const [selection, setSelection] = useState<number[]>();
  const [applicationId, setApplicationId] = useState<number>();
  const inputs = draft ?? parseSavedExpenses(savedExpenses);

  if (favoritesQuery.isInitializing || favoritesQuery.isLoading) {
    return <p role="status">Loading saved properties…</p>;
  }

  if (
    favoritesQuery.sessionError ||
    !favoritesQuery.isTenant ||
    favoritesQuery.accountId !== accountId ||
    !favoritesQuery.data
  ) {
    return (
      <p role="alert">Unable to load your saved properties. Please refresh.</p>
    );
  }

  const favorites = favoritesQuery.data;
  const favoriteById = new Map(
    favorites.map((property) => [property.id, property]),
  );

  const selectedIds = (
    (favorites.length > minimum ? selection : undefined) ??
    favorites.slice(0, favorites.length > limit ? 3 : limit).map(({ id }) => id)
  ).filter((id) => favoriteById.has(id));

  const selected = selectedIds.flatMap((id) => {
    const property = favoriteById.get(id);
    return property ? [property] : [];
  });

  const selectedSet = new Set(selectedIds);
  const comparison = compareFavorites(selected, inputs);
  const applicationProperty = selected.find(({ id }) => id === applicationId);

  function updateExpenses(next: ExpenseInputs) {
    setDraft(next);
    if (calculateExpenses(0, next).estimate)
      saveEstimatedExpenses(accountId, next);
  }

  return (
    <section
      className={`${styles.page} ${comparisonStyles.page}`}
      aria-labelledby="compare-title"
    >
      <Link className={comparisonStyles.backLink} href="/tenants/favorites">
        <ArrowLeft size={15} aria-hidden="true" />
        Back to favorites
      </Link>
      <header className={styles.intro}>
        <div>
          <h1 id="compare-title">Compare favorites</h1>
          <p className={`${styles.lead} ${comparisonStyles.introLead}`}>
            Compare rent, move-in costs, and availability for up to four saved
            properties.
          </p>
        </div>
        {favorites.length >= minimum && (
          <div className={styles.toolbar}>
            <p aria-live="polite">
              <strong>{selected.length}</strong> of {limit} selected
            </p>
          </div>
        )}
      </header>

      {removalFailed && (
        <p className={styles.feedback} role="alert">
          Unable to remove the favorite. Please try again.
        </p>
      )}

      {favorites.length > minimum && (
        <div
          className={comparisonStyles.selector}
          role="group"
          aria-label="Saved properties included in comparison"
        >
          <span className={comparisonStyles.selectorLabel} aria-hidden="true">
            Saved homes
          </span>
          {favorites.map(({ id, name }) => {
            const checked = selectedSet.has(id);
            return (
              <button
                key={id}
                type="button"
                className={comparisonStyles.chip}
                aria-pressed={checked}
                disabled={
                  isRemoving ||
                  (checked
                    ? selected.length <= minimum
                    : selected.length >= limit)
                }
                onClick={() =>
                  setSelection(
                    checked
                      ? selectedIds.filter((propertyId) => propertyId !== id)
                      : [...selectedIds, id],
                  )
                }
              >
                {name}
              </button>
            );
          })}
        </div>
      )}

      {favorites.length < minimum ? (
        <div className={styles.empty}>
          <h2>Save at least two properties to compare</h2>
          <p>
            Choose another property from search to see costs and features side
            by side.
          </p>
          <Link
            className={styles.primary}
            href={favorites.length === 0 ? "/search" : "/tenants/favorites"}
          >
            {favorites.length === 0 ? "Search properties" : "Back to favorites"}
          </Link>
        </div>
      ) : selected.length < minimum ? (
        <div className={styles.empty}>
          <h2>Choose at least two properties to compare</h2>
          <button
            className={styles.primary}
            type="button"
            onClick={() => setSelection(undefined)}
          >
            Restore comparison
          </button>
        </div>
      ) : (
        <>
          <FavoritesComparisonTable
            comparison={comparison}
            today={today}
            isRemoving={isRemoving}
            onRemove={(propertyId) => toggle({ propertyId, isFavorite: false })}
            onApply={setApplicationId}
          />
          <CompareExpenseEstimator inputs={inputs} onChange={updateExpenses} />
          <footer className={comparisonStyles.footnote}>
            <p>
              Monthly estimates add fees and utilities to rent. Move-in cost
              includes the first month of rent, the deposit, and the application fee.
              {currentMonthlyRent !== undefined &&
                ` Your current contract rent is ${expenseCurrency.format(currentMonthlyRent)} per month.`}
            </p>
            <Link href="/tenants/expenses">
              Open expenses calculator{" "}
              <ArrowRight size={14} aria-hidden="true" />
            </Link>
          </footer>
        </>
      )}

      {applicationProperty && (
        <ApplicationModal
          key={applicationProperty.id}
          property={applicationProperty}
          onClose={() => setApplicationId(undefined)}
        />
      )}
    </section>
  );
}
