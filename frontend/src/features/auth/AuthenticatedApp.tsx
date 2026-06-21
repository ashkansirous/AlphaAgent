import { logout } from '../../api/auth';
import type { CurrentUser } from '../../api/types';
import { PortfolioPage } from '../../pages/PortfolioPage';

interface Props {
  user: CurrentUser;
}

export function AuthenticatedApp({ user }: Props) {
  const signOut = async () => {
    await logout();
    window.location.reload();
  };

  return (
    <main className="shell">
      <header className="app-header">
        <span className="brand">AlphaAgent</span>
        <span className="muted">{user.email}</span>
        <button type="button" onClick={signOut}>
          Sign out
        </button>
      </header>
      <PortfolioPage />
    </main>
  );
}
