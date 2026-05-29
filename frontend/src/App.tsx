import { HealthPage } from './pages/HealthPage';

// Thin shell: mounts pages/providers only. Feature logic lives in pages + hooks.
export default function App() {
  return <HealthPage />;
}
