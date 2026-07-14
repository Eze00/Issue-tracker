interface DeleteConfirmationModalProps {
  issueTitle: string;
  isDeleting: boolean;
  onConfirm: () => void;
  onCancel: () => void;
}

export function DeleteConfirmationModal({
  issueTitle,
  isDeleting,
  onConfirm,
  onCancel,
}: DeleteConfirmationModalProps) {
  return (
    <div className="modal-overlay">
      <div className="modal">
        <p>Delete "{issueTitle}"? This can't be undone.</p>
        <div className="modal-actions">
          <button type="button" onClick={onCancel} disabled={isDeleting}>
            Cancel
          </button>
          <button type="button" className="danger" onClick={onConfirm} disabled={isDeleting}>
            {isDeleting ? 'Deleting…' : 'Delete'}
          </button>
        </div>
      </div>
    </div>
  );
}
