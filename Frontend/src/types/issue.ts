export const Status = {
  Open: 0,
  InProgress: 1,
  Resolved: 2,
  Closed: 3,
} as const;

export type Status = (typeof Status)[keyof typeof Status];

export const Priority = {
  Low: 0,
  Medium: 1,
  High: 2,
  Critical: 3,
} as const;

export type Priority = (typeof Priority)[keyof typeof Priority];

export interface Issue {
  id: number;
  title: string;
  description: string | null;
  status: Status;
  priority: Priority;
  createdAt: string;
  updatedAt: string;
}

export interface CreateIssueDto {
  title: string;
  description?: string;
  priority: Priority;
}

export interface UpdateIssueDto {
  title: string;
  description?: string;
  status: Status;
  priority: Priority;
}

export interface IssueFilters {
  status?: Status;
  priority?: Priority;
  search?: string;
}