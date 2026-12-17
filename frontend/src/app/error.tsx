"use client";

import Link from "next/link";
import { useEffect } from "react";
import { ArrowRight, RotateCw } from "lucide-react";

interface ErrorPageProps {
  error: Error & { digest?: string };
  reset: () => void;
}

export default function ErrorPage({ error, reset }: ErrorPageProps) {
  useEffect(() => {
    console.error(error);
  }, [error]);

  return (
    <div className="bg-background text-foreground flex min-h-screen flex-col">
      <section
        aria-labelledby="error-title"
        className="flex flex-1 flex-col justify-center gap-8 px-6 py-20 md:px-12 lg:px-[12%]"
      >
        <p className="text-muted-foreground flex items-center gap-2.5 text-[10px] font-semibold tracking-[0.2em]">
          <span
            aria-hidden="true"
            className="bg-chart-2 size-1.5 rounded-full"
          />
          SOMETHING WENT WRONG
        </p>

        <h1
          id="error-title"
          className="max-w-2xl text-5xl leading-[0.95] font-medium tracking-[-0.04em] md:text-7xl"
        >
          We couldn&apos;t load{" "}
          <em className="font-serif font-normal">this page.</em>
        </h1>

        <p className="text-muted-foreground max-w-md text-sm leading-relaxed">
          The page may be temporarily unavailable. Try again in a moment, or
          return to the homepage to keep exploring.
        </p>

        <div className="flex flex-wrap items-center gap-6">
          <button
            type="button"
            onClick={reset}
            className="bg-primary text-primary-foreground focus-visible:outline-ring inline-flex items-center gap-2.5 px-5 py-3.5 text-sm transition-opacity hover:opacity-80 focus-visible:outline-2 focus-visible:outline-offset-2"
          >
            <RotateCw size={15} aria-hidden="true" />
            Try again
          </button>

          <Link
            href="/"
            className="border-border inline-flex items-center gap-2 border-b pb-1 text-sm whitespace-nowrap transition-opacity hover:opacity-70"
          >
            Back to homepage
            <ArrowRight size={15} aria-hidden="true" />
          </Link>
        </div>

        <p className="text-muted-foreground text-xs">
          Still having trouble?{" "}
          <a
            href="mailto:hello@homely.com"
            className="underline underline-offset-4 hover:opacity-70"
          >
            hello@homely.com
          </a>
        </p>
      </section>
    </div>
  );
}
