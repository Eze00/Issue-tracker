import { useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { ErrorMessage } from '../components/ErrorMessage';
import { IssueForm } from '../components/IssueForm';
import type { IssueFormValues } from '../components/IssueForm';
import { LoadingSpinner } from '../components/LoadingSpinner';
import { useIssue } from '../hooks/useIssue';
import { issueService } from '../services/issueService';

export function EditIssue() {
  const { id } = useParams<{ id: string }>();
  const issueId = Number(id);
  const navigate = useNavigate();
  const { issue, loading, error } = useIssue(issueId);
  const [isSaving, setIsSaving] = useState(false);
  const [saveError, setSaveError] = useState<string | null>(null);

  const handleSubmit = async (values: IssueFormValues) => {
    setIsSaving(true);
    setSaveError(null);
    try {
      await issueService.updateIssue(issueId, {
        title: values.title,
        description: values.description || undefined,
        priority: values.priority,
        status: values.status,
      });
      navigate('/');
    } catch (err) {
      setSaveError(err instanceof Error ? err.message : 'Failed to update issue.');
    } finally {
      setIsSaving(false);
    }
  };

  if (loading) return <LoadingSpinner />;
  if (error) return <ErrorMessage message={error} />;
  if (!issue) return null;

  return (
    <div className="edit-issue-page">
      <h1>Edit Issue</h1>
      {saveError && <ErrorMessage message={saveError} />}
      <IssueForm initialValues={issue} showStatus isSaving={isSaving} onSubmit={handleSubmit} />
    </div>
  );
}
