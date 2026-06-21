import { getJson, sendNoContent } from './client';
import type { CurrentUser } from './types';

// Full-page navigation: the backend challenges Google and redirects back with a
// session cookie, so this is a browser redirect, not a fetch.
export const LOGIN_URL = '/api/auth/login';

export function getCurrentUser(signal?: AbortSignal): Promise<CurrentUser> {
  return getJson<CurrentUser>('/auth/me', signal);
}

export function logout(): Promise<void> {
  return sendNoContent('POST', '/auth/logout');
}
