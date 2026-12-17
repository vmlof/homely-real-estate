"use client";

import { AnimatePresence, motion, useReducedMotion } from "framer-motion";
import { useId, useState } from "react";
import styles from "@/app/(dashboard)/managers/manager.module.css";
import type { SessionUser } from "@/lib/auth/auth-types";
import type { ManagerApplication } from "../schema";
import ManagerApplicationCard from "./manager-application-card";

const filters = ["All", "Pending", "Approved", "Denied"] as const;
type Filter = (typeof filters)[number];

interface ApplicationListProps {
  applications: ManagerApplication[];
  counts: Record<Filter, number>;
  user: SessionUser;
}

export default function ManagerApplicationList({
  applications,
  counts,
  user,
}: ApplicationListProps) {
  const [filter, setFilter] = useState<Filter>("All");
  const listId = useId();
  const reduceMotion = useReducedMotion();
  const visible =
    filter === "All"
      ? applications
      : applications.filter(({ status }) => status === filter);
  const transition = {
    duration: reduceMotion ? 0 : 0.24,
    ease: [0.2, 0.65, 0.3, 1] as const,
  };

  return (
    <section aria-labelledby={`${listId}-title`}>
      <div className={styles.applicationsHeading}>
        <h2 id={`${listId}-title`} className={styles.sectionTitle}>
          All applications
        </h2>
        <div
          role="group"
          aria-label="Filter applications by status"
          className={styles.filters}
        >
          {filters.map((option) => (
            <button
              key={option}
              type="button"
              className={styles.filter}
              aria-pressed={filter === option}
              aria-controls={listId}
              onClick={() => setFilter(option)}
            >
              {filter === option && (
                <motion.span
                  layoutId={
                    reduceMotion ? undefined : `application-filter-${listId}`
                  }
                  className={styles.filterSelection}
                  transition={transition}
                  aria-hidden="true"
                />
              )}
              {option}{" "}
              <span className={styles.filterCount}>{counts[option]}</span>
            </button>
          ))}
        </div>
      </div>

      <p className="sr-only" aria-live="polite">
        {visible.length} {visible.length === 1 ? "application" : "applications"}{" "}
        shown.
      </p>
      <ul id={listId} className={styles.applicationList}>
        <AnimatePresence initial={false} mode="popLayout">
          {visible.map((application) => (
            <motion.li
              key={application.id}
              layout={reduceMotion ? false : "position"}
              initial={reduceMotion ? false : { opacity: 0, y: 7 }}
              animate={{ opacity: 1, y: 0 }}
              exit={{
                opacity: 0,
                y: reduceMotion ? 0 : -5,
                pointerEvents: "none",
              }}
              transition={transition}
            >
              <ManagerApplicationCard
                application={application}
                eagerPhoto={application.id === applications[0]?.id}
                user={user}
              />
            </motion.li>
          ))}
          {visible.length === 0 && (
            <motion.li
              key="empty"
              layout={reduceMotion ? false : "position"}
              initial={reduceMotion ? false : { opacity: 0, y: 7 }}
              animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0 }}
              transition={transition}
              className={`${styles.panel} text-muted-foreground p-6 text-sm`}
            >
              {filter === "All"
                ? "You have no applications yet."
                : `No ${filter.toLowerCase()} applications.`}
            </motion.li>
          )}
        </AnimatePresence>
      </ul>
    </section>
  );
}
