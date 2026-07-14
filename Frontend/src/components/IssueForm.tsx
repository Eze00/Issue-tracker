import { useState } from 'react';
import type { FormEvent } from 'react';
import { Priority, Status } from '../types/issue';
import type { Issue } from '../types/issue';

export interface IssueFormValues {
  title: string;
  description: string;
  priority: Priority;
  status: Status;
}

interface IssueFormProps {
  initialValues?: Issue;
  showStatus: boolean;
  isSaving: boolean;
  onSubmit: (values: IssueFormValues) => void;
}

export function IssueForm({ initialValues, showStatus, isSaving, onSubmit }: IssueFormProps) {
  const [title, setTitle] = useState(initialValues?.title ?? '');
  const [description, setDescription] = useState(initialValues?.description ?? '');
  const [priority, setPriority] = useState<Priority>(initialValues?.priority ?? Priority.Medium);
  const [status, setStatus] = useState<Status>(initialValues?.status ?? Status.Open);

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault();
    onSubmit({ title, description, priority, status });
  };

  return (
    <form className="issue-form" onSubmit={handleSubmit}>
      <label htmlFor="title">Title</label>
      <input
        id="title"
        value={title}
        onChange={(e) => setTitle(e.target.value)}
        maxLength={100}
        required
      />

      <label htmlFor="description">Description</label>
      <textarea
        id="description"
        value={description}
        onChange={(e) => setDescription(e.target.value)}
        maxLength={1000}
      />

      <label htmlFor="priority">Priority</label>
      <select
        id="priority"
        value={priority}
        onChange={(e) => setPriority(Number(e.target.value) as Priority)}
      >
        <option value={Priority.Low}>Low</option>
        <option value={Priority.Medium}>Medium</option>
        <option value={Priority.High}>High</option>
        <option value={Priority.Critical}>Critical</option>
      </select>

      {showStatus && (
        <>
          <label htmlFor="status">Status</label>
          <select
            id="status"
            value={status}
            onChange={(e) => setStatus(Number(e.target.value) as Status)}
          >
            <option value={Status.Open}>Open</option>
            <option value={Status.InProgress}>In Progress</option>
            <option value={Status.Resolved}>Resolved</option>
            <option value={Status.Closed}>Closed</option>
          </select>
        </>
      )}

      <button type="submit" disabled={isSaving}>
        {isSaving ? 'Saving…' : 'Save'}
      </button>
    </form>
  );
}
