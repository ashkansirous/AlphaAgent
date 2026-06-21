import { LOGIN_URL } from '../../api/auth';

// Kicks off the server-side Google OIDC flow via a full-page navigation.
export function LoginView() {
  const signIn = () => {
    window.location.href = LOGIN_URL;
  };

  return (
    <section className="card login">
      <h1>AlphaAgent</h1>
      <p>Sign in to build your portfolio and track it as a live treemap.</p>
      <button type="button" className="primary" onClick={signIn}>
        Sign in with Google
      </button>
    </section>
  );
}
