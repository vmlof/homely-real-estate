"use client";

import { ArrowLeft, ArrowRight } from "lucide-react";
import { useCallback, useEffect, useRef, useState } from "react";
import type { PropertyReviews as ReviewsData } from "../../reviews-schema";
import styles from "./listing.module.css";

const dateFormat = new Intl.DateTimeFormat("en-US", {
  dateStyle: "medium",
  timeZone: "UTC",
});
const monthFormat = new Intl.DateTimeFormat("en-US", {
  month: "short",
  year: "numeric",
  timeZone: "UTC",
});

function formatMonth(month: string) {
  return monthFormat.format(new Date(`${month}-01T00:00:00Z`));
}

interface PropertyReviewsProps {
  data?: ReviewsData;
  isError: boolean;
  onRetry: () => void;
}

export default function PropertyReviews({
  data,
  isError,
  onRetry,
}: PropertyReviewsProps) {
  const track = useRef<HTMLUListElement>(null);
  const [{ first, visible }, setRange] = useState({ first: 0, visible: 1 });
  const count = data?.reviews.length ?? 0;

  const updateRange = useCallback(() => {
    const list = track.current;
    const card = list?.firstElementChild;
    if (!list || !card) return;

    const width = card.getBoundingClientRect().width;
    if (width <= 0) return;
    const step = width + 16;
    const visible = Math.min(
      count,
      Math.max(1, Math.round((list.clientWidth + 16) / step)),
    );
    const first = Math.min(
      count - visible,
      Math.max(0, Math.round(list.scrollLeft / step)),
    );
    setRange({ first, visible });
  }, [count]);

  useEffect(() => {
    if (!track.current) return;

    const observer = new ResizeObserver(updateRange);
    observer.observe(track.current);
    return () => observer.disconnect();
  }, [updateRange]);

  function move(step: number) {
    const list = track.current;
    const card = list?.firstElementChild;
    if (!list || !card) return;

    const motion = window.matchMedia("(prefers-reduced-motion: reduce)");
    list.scrollTo({
      left: (first + step) * (card.getBoundingClientRect().width + 16),
      behavior: motion.matches ? "instant" : "smooth",
    });
  }

  return (
    <section
      className={styles.reviewsSection}
      id="tenant-reviews"
      aria-labelledby="tenant-reviews-title"
    >
      <div className={styles.reviewsHeading}>
        <h2 className={styles.reviewsTitle} id="tenant-reviews-title">
          Tenant reviews
          {data?.summary.averageRating != null && (
            <span>
              ★ {data.summary.averageRating.toFixed(1)} ·{" "}
              {data.summary.totalCount} verified{" "}
              {data.summary.totalCount === 1 ? "review" : "reviews"}
            </span>
          )}
        </h2>
        {count > 1 && (
          <div className={styles.reviewControls}>
            <span className={styles.reviewRange} aria-live="polite">
              {visible > 1 ? `${first + 1}–${first + visible}` : first + 1} of{" "}
              {count}
            </span>
            {count <= 10 && (
              <div className={styles.reviewProgress} aria-hidden>
                {data?.reviews.map(({ id }, index) => (
                  <span
                    key={id}
                    data-active={index >= first && index < first + visible}
                  />
                ))}
              </div>
            )}
            <div className={styles.reviewArrows}>
              <button
                className={styles.outline}
                type="button"
                aria-label="Previous reviews"
                disabled={first === 0}
                onClick={() => move(-1)}
              >
                <ArrowLeft size={14} aria-hidden />
              </button>
              <button
                className={styles.outline}
                type="button"
                aria-label="Next reviews"
                disabled={first + visible >= count}
                onClick={() => move(1)}
              >
                <ArrowRight size={14} aria-hidden />
              </button>
            </div>
          </div>
        )}
      </div>
      {!data ? (
        <div className={styles.reviewPanel}>
          {isError ? (
            <>
              <p role="alert">Unable to load tenant reviews.</p>
              <button
                type="button"
                onClick={onRetry}
                className={styles.textLink}
              >
                Try again
              </button>
            </>
          ) : (
            <p role="status">Loading tenant reviews…</p>
          )}
        </div>
      ) : count === 0 ? (
        <p className={styles.reviewPanel}>No tenant reviews yet.</p>
      ) : (
        <ul
          ref={track}
          className={styles.reviewList}
          aria-label="Verified tenant reviews"
          tabIndex={0}
          onScroll={updateRange}
        >
          {data.reviews.map((review) => (
            <li key={review.id}>
              <article className={styles.reviewPanel}>
                <div className={styles.reviewByline}>
                  <span className={styles.reviewAvatar} aria-hidden>
                    {Array.from(review.authorDisplayName)[0]}
                  </span>
                  <div>
                    <strong>{review.authorDisplayName}</strong>
                    <p className={styles.reviewMeta}>
                      <time dateTime={review.publishedAt}>
                        {dateFormat.format(new Date(review.publishedAt))}
                      </time>
                      {" · "}
                      {formatMonth(review.leaseStartMonth)} –{" "}
                      {formatMonth(review.leaseEndMonth)}
                    </p>
                  </div>
                  <span
                    className={styles.reviewScore}
                    aria-label={`${review.rating} out of 5 stars`}
                  >
                    ★ {review.rating}
                  </span>
                </div>
                <div className={styles.reviewText}>
                  {review.title && (
                    <h3 className="font-semibold">{review.title}</h3>
                  )}
                  {review.message && <p>“{review.message}”</p>}
                </div>
              </article>
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}
