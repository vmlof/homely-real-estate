import { Download } from "lucide-react";
import { Button } from "@/components/ui/button";

export default function DownloadAgreementButton() {
  return (
    <Button type="button" variant="outline" disabled>
      <Download aria-hidden="true" />
      Download Agreement
    </Button>
  );
}
