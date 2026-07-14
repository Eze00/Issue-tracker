import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { ErrorMessage } from '../components/ErrorMessage';
import { IssueForm } from '../components/IssueForm';
import type { IssueFormValues } from '../components/IssueForm';
import { issueService } from '../services/issueService';

export function CreateIssue() {
  const navigate = useNavigate();
  const [isSaving, setIsSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleSubmit = async (values: IssueFormValues) => {
    setIsSaving(true);
    setError(null);
    try {
      await issueService.createIssue({
        title: values.title,
        description: values.description || undefined,
        priority: values.priority,
      });
      navigate('/');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to create issue.');
    } finally {
      setIsSaving(false);
    }
  };

  return (
    <div className="create-issue-page">
      <h1>Create Issue</h1>
      {error && <ErrorMessage message={error} />}
      <IssueForm showStatus={false} isSaving={isSaving} onSubmit={handleSubmit} />
    </div>
  );
}
