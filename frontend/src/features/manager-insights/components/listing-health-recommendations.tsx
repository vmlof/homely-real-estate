import { Check, ChevronRight } from "lucide-react";

interface ListingHealthRecommendationsProps {
  propertyId: number;
  recommendations: readonly string[];
}

export default function ListingHealthRecommendations({
  propertyId,
  recommendations,
}: ListingHealthRecommendationsProps) {
  return (
    <section aria-labelledby={`listing-recommendations-${propertyId}`}>
      <h3
        id={`listing-recommendations-${propertyId}`}
        className="mb-2 text-sm font-semibold"
      >
        Recommended improvements
      </h3>
      {recommendations.length ? (
        <ul className="text-muted-foreground grid gap-2 text-sm">
          {recommendations.map((recommendation, index) => (
            <li key={`${index}-${recommendation}`} className="flex gap-2">
              <ChevronRight
                className="text-primary mt-0.5 size-4 shrink-0"
                aria-hidden="true"
              />
              {recommendation}
            </li>
          ))}
        </ul>
      ) : (
        <p className="text-primary flex gap-2 text-sm">
          <Check className="size-4 shrink-0" aria-hidden="true" /> This listing
          is optimized.
        </p>
      )}
    </section>
  );
}
