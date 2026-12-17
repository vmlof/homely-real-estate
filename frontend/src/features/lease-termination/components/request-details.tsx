import type { TerminationRequest } from "../schemas";

const formatter = new Intl.DateTimeFormat("en-US", {
  dateStyle: "medium",
  timeZone: "UTC",
});

export function formatTerminationDate(value: string) {
  return formatter.format(new Date(value));
}

interface RequestDetailsProps {
  request: TerminationRequest;
}

export default function RequestDetails({ request }: RequestDetailsProps) {
  return (
    <>
      <dl className="grid gap-3 text-sm sm:grid-cols-2">
        <div>
          <dt className="text-muted-foreground">Status</dt>
          <dd className="font-medium">{request.status}</dd>
        </div>
        <div>
          <dt className="text-muted-foreground">Requested last day</dt>
          <dd>{formatTerminationDate(request.requestedEndDate)}</dd>
        </div>
        <div>
          <dt className="text-muted-foreground">Lease end when requested</dt>
          <dd>{formatTerminationDate(request.leaseEndDateAtSubmission)}</dd>
        </div>
        <div>
          <dt className="text-muted-foreground">Submitted</dt>
          <dd>{formatTerminationDate(request.submittedAt)}</dd>
        </div>
        {request.approvedEndDate && (
          <div>
            <dt className="text-muted-foreground">Approved last day</dt>
            <dd>{formatTerminationDate(request.approvedEndDate)}</dd>
          </div>
        )}
        {request.decidedAt && (
          <div>
            <dt className="text-muted-foreground">Decided</dt>
            <dd>{formatTerminationDate(request.decidedAt)}</dd>
          </div>
        )}
      </dl>
      {request.message && (
        <p className="mt-3 text-sm wrap-break-word whitespace-pre-wrap">
          {request.message}
        </p>
      )}
    </>
  );
}
