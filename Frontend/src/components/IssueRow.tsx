import { Link } from 'react-router-dom';
import { Priority, Status } from '../types/issue';
import type { Issue } from '../types/issue';

interface IssueRowProps {
  issue: Issue;
  onDeleteClick: (issue: Issue) => void;
}

const statusLabels: Record<Status, string> = {
  [Status.Open]: 'Open',
  [Status.InProgress]: 'In Progress',
  [Status.Resolved]: 'Resolved',
  [Status.Closed]: 'Closed',
};

const priorityLabels: Record<Priority, string> = {
  [Priority.Low]: 'Low',
  [Priority.Medium]: 'Medium',
  [Priority.High]: 'High',
  [Priority.Critical]: 'Critical',
};

export function IssueRow({ issue, onDeleteClick }: IssueRowProps) {
  return (
    <tr>
      <td>
        <Link to={`/issues/${issue.id}/edit`}>{issue.title}</Link>
      </td>
      <td>{issue.description || '—'}</td>
      <td>
        <span className="priority-pill" data-priority={issue.priority}>
          {priorityLabels[issue.priority]}
        </span>
      </td>
      <td>
        <span className="status-pill" data-status={issue.status}>
          {statusLabels[issue.status]}
        </span>
      </td>
      <td>{issue.id}</td>
      <td>{new Date(issue.createdAt).toLocaleString()}</td>
      <td>{new Date(issue.updatedAt).toLocaleString()}</td>
      <td>
        <button type="button" onClick={() => onDeleteClick(issue)}>
          Delete
        </button>
      </td>
    </tr>
  );
}