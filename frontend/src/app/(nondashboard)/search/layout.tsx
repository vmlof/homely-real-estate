import NavBar from "@/components/NavBar";
import { DM_Sans, Playfair_Display } from "next/font/google";
import { getSession } from "@/lib/session";
import listingStyles from "@/features/properties/components/details/listing.module.css";
import styles from "./search-layout.module.css";

const sans = DM_Sans({ subsets: ["latin"], variable: "--listing-sans" });
const serif = Playfair_Display({
  subsets: ["latin"],
  variable: "--listing-serif",
});

interface SearchLayoutProps {
  children: React.ReactNode;
}

export default async function SearchLayout({ children }: SearchLayoutProps) {
  const session = await getSession();

  return (
    <div
      className={`${styles.searchShell} ${listingStyles.detailsTheme} ${sans.variable} ${serif.variable}`}
    >
      <NavBar
        user={session?.user ?? null}
        displayName={null}
        showFavorites
        listingMenuClassName={styles.listingMenu}
      />
      <div className={styles.searchContent}>{children}</div>
    </div>
  );
}
