export const leaseStatusStyles = {
  Active: "bg-accent text-accent-foreground",
  Upcoming: "bg-secondary text-secondary-foreground",
  Ended: "bg-muted text-muted-foreground",
};

export const usd = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
});
const dateFormat = new Intl.DateTimeFormat("en-US", {
  dateStyle: "medium",
  timeZone: "UTC",
});
export function displayDate(value: string) {
  return (
    <time dateTime={value}>
      {dateFormat.format(new Date(`${value}T00:00:00Z`))}
    </time>
  );
}
