import {
  calculateExpenses,
  expenseDefaults,
  type ExpenseInputs,
} from "@/features/expenses/expense-estimate";
import type { FavoriteProperty } from "@/types";

const moneyInCents = (amount: number) => Math.round(amount * 100);

export function verifiedReviewCaption(count: number) {
  if (count === 0) return "No verified reviews yet";
  if (count === 1) return "1 verified review — limited sample";
  return `${count} verified reviews`;
}

function uniqueWinner<T extends { property: FavoriteProperty }>(
  items: readonly T[],
  value: (item: T) => number | null,
  order: (first: number, second: number) => number,
) {
  const ranked = items
    .flatMap((item) => {
      const score = value(item);
      return score === null ? [] : [{ id: item.property.id, score }];
    })
    .sort((first, second) => order(first.score, second.score));
  const [best, second] = ranked;
  return best && second && best.score !== second.score ? best.id : null;
}

export function compareFavorites(
  properties: readonly FavoriteProperty[],
  expenses: ExpenseInputs = expenseDefaults,
) {
  const items = properties.map((property) => {
    const monthlyRent = moneyInCents(property.pricePerMonth);
    const monthlyCost =
      calculateExpenses(property.pricePerMonth, { ...expenses, income: "" })
        .estimate?.total ?? null;
    const moveInCost =
      monthlyRent +
      moneyInCents(property.securityDeposit) +
      moneyInCents(property.applicationFee);
    const reviewCount = property.reviewsCount ?? property.numberOfReviews ?? 0;

    return {
      property,
      monthlyRent,
      monthlyCost,
      moveInCost,
      reviewCount,
      reviewCaption: verifiedReviewCaption(reviewCount),
    };
  });

  return {
    items,
    lowestRent: uniqueWinner(
      items,
      (item) => item.monthlyRent,
      (a, b) => a - b,
    ),
    largestArea: uniqueWinner(
      items,
      (item) => item.property.squareFeet,
      (a, b) => b - a,
    ),
    lowestMonthlyCost: uniqueWinner(
      items,
      (item) => item.monthlyCost,
      (a, b) => a - b,
    ),
    lowestMoveInCost: uniqueWinner(
      items,
      (item) => item.moveInCost,
      (a, b) => a - b,
    ),
  };
}
