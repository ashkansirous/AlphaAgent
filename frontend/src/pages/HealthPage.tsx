import { useHealth } from '../hooks/useHealth';

export function HealthPage() {
  const health = useHealth();

  return (
    <main>
      <h1>AlphaAgent</h1>
      <section>
        <h2>Backend health</h2>
        {health.state === 'loading' && <p>Checking…</p>}
        {health.state === 'success' && <p>Status: {health.status}</p>}
        {health.state === 'error' && <p>Unavailable: {health.message}</p>}
      </section>
    </main>
  );
}
