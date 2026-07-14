import { useState } from "react";
import { ErrorMessage } from "../components/ErrorMessage";
import { IssueTable } from "../components/IssueTable";
import { LoadingSpinner } from "../components/LoadingSpinner";
import { useIssues } from "../hooks/useIssues";
import { Priority, Status } from "../types/issue";

export function Home() {
  const [search, setSearch] = useState("");
  const [status, setStatus] = useState<Status | undefined>(undefined);
  const [priority, setPriority] = useState<Priority | undefined>(undefined);

  const { issues, loading, error, refetch } = useIssues({
    search,
    status,
    priority,
  });

  return (
    <div className="home-page">
      <div className="toolbar">
        <input
          type="search"
          placeholder="Search"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />

        <select
          value={status ?? ""}
          onChange={(e) =>
            setStatus(
              e.target.value === ""
                ? undefined
                : (Number(e.target.value) as Status),
            )
          }
        >
          <option value="">All statuses</option>
          <option value={Status.Open}>Open</option>
          <option value={Status.InProgress}>In Progress</option>
          <option value={Status.Resolved}>Resolved</option>
          <option value={Status.Closed}>Closed</option>
        </select>

        <select
          value={priority ?? ""}
          onChange={(e) =>
            setPriority(
              e.target.value === ""
                ? undefined
                : (Number(e.target.value) as Priority),
            )
          }
        >
          <option value="">All priorities</option>
          <option value={Priority.Low}>Low</option>
          <option value={Priority.Medium}>Medium</option>
          <option value={Priority.High}>High</option>
          <option value={Priority.Critical}>Critical</option>
        </select>
      </div>

      {loading && <LoadingSpinner />}
      {error && <ErrorMessage message={error} />}
      {!loading && !error && issues.length === 0 && (
        <p className="empty-state">No issues found.</p>
      )}
      {!loading && !error && issues.length > 0 && (
        <IssueTable issues={issues} onIssueDeleted={refetch} />
      )}
    </div>
  );
}
