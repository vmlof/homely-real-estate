import { Heart } from "lucide-react";

interface Props {
  isFavorite: boolean;
  disabled?: boolean;
  className: string;
  iconClassName: string;
  onClick?: () => void;
}

export default function PropertyFavoriteButton({
  isFavorite,
  disabled,
  className,
  iconClassName,
  onClick,
}: Props) {
  return (
    <button
      type="button"
      aria-label="Favorite property"
      aria-pressed={isFavorite}
      disabled={disabled}
      className={className}
      onClick={onClick}
    >
      <Heart
        className={`${iconClassName} ${
          isFavorite ? "fill-red-500 text-red-500" : "text-gray-600"
        }`}
      />
    </button>
  );
}
