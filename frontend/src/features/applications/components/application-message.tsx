import { cn } from "cn";

interface ApplicationMessageProps {
  message: string | null;
  className?: string;
}

export default function ApplicationMessage({
  message,
  className,
}: ApplicationMessageProps) {
  if (!message?.trim()) return null;

  return (
    <div
      className={cn(
        "border-border bg-muted/50 min-w-0 rounded-lg border p-3 text-sm",
        className,
      )}
    >
      <p className="text-foreground font-semibold">Message from applicant</p>
      <p className="text-muted-foreground mt-1 leading-relaxed wrap-anywhere whitespace-pre-wrap">
        {message}
      </p>
    </div>
  );
}
