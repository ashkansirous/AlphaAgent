import { AuthenticatedApp } from './features/auth/AuthenticatedApp';
import { LoginView } from './features/auth/LoginView';
import { useCurrentUser } from './hooks/useCurrentUser';

// Thin shell: resolves the session, then renders either the login screen or the
// authenticated app. Feature logic lives in features/ + hooks/.
export default function App() {
  const auth = useCurrentUser();

  if (auth.state === 'loading') {
    return <main className="shell"><p className="empty">Loading…</p></main>;
  }

  if (auth.state === 'anonymous') {
    return <main className="shell"><LoginView /></main>;
  }

  return <AuthenticatedApp user={auth.user} />;
}
