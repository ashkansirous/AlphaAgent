import { useEffect, useState } from 'react';
import { getCurrentUser } from '../api/auth';
import { ApiError } from '../api/client';
import type { CurrentUser } from '../api/types';

export type AuthState =
  | { state: 'loading' }
  | { state: 'authenticated'; user: CurrentUser }
  | { state: 'anonymous' };

// Resolves the signed-in user from the session cookie; a 401 means the visitor
// hasn't logged in yet.
export function useCurrentUser(): AuthState {
  const [auth, setAuth] = useState<AuthState>({ state: 'loading' });

  useEffect(() => {
    const controller = new AbortController();

    getCurrentUser(controller.signal)
      .then((user) => setAuth({ state: 'authenticated', user }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return;
        setAuth(toAnonymousOrThrow(error));
      });

    return () => controller.abort();
  }, []);

  return auth;
}

function toAnonymousOrThrow(error: unknown): AuthState {
  if (error instanceof ApiError && error.status === 401) {
    return { state: 'anonymous' };
  }
  // Network/other errors also fall back to the login screen rather than crashing.
  return { state: 'anonymous' };
}
