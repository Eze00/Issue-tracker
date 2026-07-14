import type { Issue, CreateIssueDto, UpdateIssueDto, IssueFilters } from '../types/issue';

const API_URL = import.meta.env.VITE_API_URL;

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    const body = await response.json().catch(() => null);
    throw new Error(body?.message ?? 'Something went wrong.');
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json();
}

function buildQuery(filters?: IssueFilters): string {
  if (!filters) return '';

  const params = new URLSearchParams();
  if (filters.status !== undefined) params.set('status', String(filters.status));
  if (filters.priority !== undefined) params.set('priority', String(filters.priority));
  if (filters.search) params.set('search', filters.search);

  const query = params.toString();
  return query ? `?${query}` : '';
}

export const issueService = {
  async getIssues(filters?: IssueFilters): Promise<Issue[]> {
    const response = await fetch(`${API_URL}${buildQuery(filters)}`);
    return handleResponse<Issue[]>(response);
  },

  async getIssue(id: number): Promise<Issue> {
    const response = await fetch(`${API_URL}/${id}`);
    return handleResponse<Issue>(response);
  },

  async createIssue(dto: CreateIssueDto): Promise<Issue> {
    const response = await fetch(API_URL, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(dto),
    });
    return handleResponse<Issue>(response);
  },

  async updateIssue(id: number, dto: UpdateIssueDto): Promise<Issue> {
    const response = await fetch(`${API_URL}/${id}`, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(dto),
    });
    return handleResponse<Issue>(response);
  },

  async deleteIssue(id: number): Promise<void> {
    const response = await fetch(`${API_URL}/${id}`, { method: 'DELETE' });
    return handleResponse<void>(response);
  },
};
