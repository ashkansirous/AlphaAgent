const API_BASE = '/api';

// Single owner of the base URL + fetch wrapper so hooks don't hard-code paths.
// `credentials: 'include'` sends the session cookie issued after Google sign-in.
export async function getJson<T>(path: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(`${API_BASE}${path}`, { credentials: 'include', signal });
  return parse<T>(response, path);
}

export async function sendJson<T>(method: string, path: string, body?: unknown): Promise<T> {
  const response = await fetch(`${API_BASE}${path}`, {
    method,
    credentials: 'include',
    headers: body === undefined ? undefined : { 'Content-Type': 'application/json' },
    body: body === undefined ? undefined : JSON.stringify(body),
  });
  return parse<T>(response, path);
}

// For endpoints that respond with a redirect or empty body (e.g. sign-out).
export async function sendNoContent(method: string, path: string): Promise<void> {
  await fetch(`${API_BASE}${path}`, { method, credentials: 'include' });
}

export class ApiError extends Error {
  readonly status: number;

  constructor(status: number, path: string) {
    super(`Request to ${path} failed with ${status}`);
    this.name = 'ApiError';
    this.status = status;
  }
}

async function parse<T>(response: Response, path: string): Promise<T> {
  if (!response.ok) {
    throw new ApiError(response.status, path);
  }
  return (await response.json()) as T;
}
