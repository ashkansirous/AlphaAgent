import { useEffect, useState } from 'react';
import { getJson } from '../api/client';

export type HealthStatus = 'Ok' | 'Degraded' | 'Down';

interface HealthResponse {
  status: HealthStatus;
}

export type HealthState =
  | { state: 'loading' }
  | { state: 'success'; status: HealthStatus }
  | { state: 'error'; message: string };

export function useHealth(): HealthState {
  const [result, setResult] = useState<HealthState>({ state: 'loading' });

  useEffect(() => {
    const controller = new AbortController();

    getJson<HealthResponse>('/health', controller.signal)
      .then((data) => setResult({ state: 'success', status: data.status }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return;
        const message = error instanceof Error ? error.message : 'Unknown error';
        setResult({ state: 'error', message });
      });

    return () => controller.abort();
  }, []);

  return result;
}
