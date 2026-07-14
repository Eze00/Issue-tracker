import { useCallback, useEffect, useState } from "react";
import { issueService } from "../services/issueService";
import type { Issue } from "../types/issue";

interface UseIssueResult {
  issue: Issue | null;
  loading: boolean;
  error: string | null;
}

export function useIssue(id: number): UseIssueResult {
  const [issue, setIssue] = useState<Issue | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const fetchIssue = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await issueService.getIssue(id);
      setIssue(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Failed to load issue.");
    } finally {
      setLoading(false);
    }
  }, [id]);

  useEffect(() => {
    fetchIssue();
  }, [fetchIssue]);

  return { issue, loading, error };
}
