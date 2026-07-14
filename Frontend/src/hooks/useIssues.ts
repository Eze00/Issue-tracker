import { useEffect, useState } from "react";
import { issueService } from "../services/issueService";
import type { Issue, IssueFilters } from "../types/issue";

interface UseIssuesResult {
  issues: Issue[];
  loading: boolean;
  error: string | null;
  refetch: () => void;
}

export function useIssues(filters: IssueFilters): UseIssuesResult {
  const [issues, setIssues] = useState<Issue[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [reloadIndex, setReloadIndex] = useState(0);

  useEffect(() => {
    let cancelled = false;

    setLoading(true);
    setError(null);

    issueService
      .getIssues(filters)
      .then((data) => {
        if (!cancelled) setIssues(data);
      })
      .catch((err) => {
        if (!cancelled) {
          setError(
            err instanceof Error ? err.message : "Failed to load issues.",
          );
        }
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, [filters.status, filters.priority, filters.search, reloadIndex]);

  return {
    issues,
    loading,
    error,
    refetch: () => setReloadIndex((i) => i + 1),
  };
}
