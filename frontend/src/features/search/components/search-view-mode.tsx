import { Columns2, Grid3X3, List } from "lucide-react";
import styles from "@/app/(nondashboard)/search/search-page.module.css";

const modes = [
  { value: "grid-map", label: "Grid and map", Icon: Columns2 },
  { value: "list-map", label: "List and map", Icon: List },
  { value: "grid", label: "Grid only", Icon: Grid3X3 },
] as const;

export type SearchLayoutMode = (typeof modes)[number]["value"];

interface SearchViewModeProps {
  layout: SearchLayoutMode;
  onLayoutChange: (layout: SearchLayoutMode) => void;
}

export default function SearchViewMode({
  layout,
  onLayoutChange,
}: SearchViewModeProps) {
  return (
    <div className={styles.viewMode} role="group" aria-label="Results layout">
      {modes.map(({ value, label, Icon }) => (
        <button
          key={value}
          type="button"
          aria-label={label}
          title={label}
          aria-pressed={layout === value}
          onClick={() => onLayoutChange(value)}
        >
          <Icon size={17} aria-hidden="true" />
        </button>
      ))}
    </div>
  );
}
