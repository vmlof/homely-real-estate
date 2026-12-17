import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";

const roomCounts = ["1", "2", "3", "4"];

interface RoomCountSelectProps {
  room: "bed" | "bath";
  value: string;
  onValueChange: (value: string | null) => void;
  anyLabel: string;
  triggerClassName: string;
  contentClassName?: string;
}

export default function RoomCountSelect({
  room,
  value,
  onValueChange,
  anyLabel,
  triggerClassName,
  contentClassName,
}: RoomCountSelectProps) {
  const roomLabel = (count: string) =>
    `${count}+ ${room}${count === "1" ? "" : "s"}`;

  return (
    <Select value={value} onValueChange={onValueChange}>
      <SelectTrigger
        className={triggerClassName}
        aria-label={room === "bed" ? "Bedrooms" : "Bathrooms"}
      >
        <SelectValue>
          {value === "any" ? anyLabel : roomLabel(value)}
        </SelectValue>
      </SelectTrigger>
      <SelectContent className={contentClassName}>
        <SelectItem value="any">{anyLabel}</SelectItem>
        {roomCounts.map((count) => (
          <SelectItem key={count} value={count}>
            {roomLabel(count)}
          </SelectItem>
        ))}
      </SelectContent>
    </Select>
  );
}
