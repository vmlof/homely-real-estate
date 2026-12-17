import type { LucideIcon } from "lucide-react";
import { Card } from "./ui/card";
import styles from "@/app/(dashboard)/dashboard.module.css";

interface Item {
  label: string;
  value: number;
  note?: string;
  Icon: LucideIcon;
}

interface DashBoardStatsProps {
  items: Item[];
}

export default function DashboardStats({ items }: DashBoardStatsProps) {
  return (
    <div className="mb-5 grid grid-cols-1 gap-3 min-[400px]:grid-cols-3">
      {items.map(({ label, value, note, Icon }) => (
        <Card key={label} className="gap-2 p-4">
          <div className="text-muted-foreground flex items-center justify-between gap-2 text-sm">
            {label}
            <Icon className="text-primary size-4 shrink-0" aria-hidden="true" />
          </div>
          <strong className={styles.statValue}>{value}</strong>
          {note && <p className="text-primary text-xs font-medium">{note}</p>}
        </Card>
      ))}
    </div>
  );
}
