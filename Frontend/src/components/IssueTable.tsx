import { useState } from 'react';
import { issueService } from '../services/issueService';
import { DeleteConfirmationModal } from './DeleteConfirmationModal';
import { IssueRow } from './IssueRow';
import type { Issue } from '../types/issue';

interface IssueTableProps {
  issues: Issue[];
  onIssueDeleted: () => void;
}

export function IssueTable({ issues, onIssueDeleted }: IssueTableProps) {
  const [issueToDelete, setIssueToDelete] = useState<Issue | null>(null);
  const [isDeleting, setIsDeleting] = useState(false);

  const handleConfirmDelete = async () => {
    if (!issueToDelete) return;

    setIsDeleting(true);
    try {
      await issueService.deleteIssue(issueToDelete.id);
      onIssueDeleted();
    } finally {
      setIsDeleting(false);
      setIssueToDelete(null);
    }
  };

  return (
    <>
      <table className="issue-table">
        <thead>
          <tr>
            <th>Title</th>
            <th>Description</th>
            <th>Priority</th>
            <th>Status</th>
            <th>Id</th>
            <th>Created At</th>
            <th>Updated At</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          {issues.map((issue) => (
            <IssueRow key={issue.id} issue={issue} onDeleteClick={setIssueToDelete} />
          ))}
        </tbody>
      </table>

      {issueToDelete && (
        <DeleteConfirmationModal
          issueTitle={issueToDelete.title}
          isDeleting={isDeleting}
          onConfirm={handleConfirmDelete}
          onCancel={() => setIssueToDelete(null)}
        />
      )}
    </>
  );
}
