import { CreatePortfolioForm } from '../features/portfolio/CreatePortfolioForm';
import { PortfolioView } from '../features/portfolio/PortfolioView';
import { usePortfolio } from '../features/portfolio/usePortfolio';

export function PortfolioPage() {
  const { state, busy, create, addHolding, removeHolding } = usePortfolio();

  if (state.status === 'loading') {
    return <p className="empty">Loading your portfolio…</p>;
  }

  if (state.status === 'error') {
    return <p className="error">Couldn’t load your portfolio: {state.message}</p>;
  }

  if (state.portfolio === null) {
    return <CreatePortfolioForm busy={busy} onCreate={create} />;
  }

  return (
    <PortfolioView
      portfolio={state.portfolio}
      busy={busy}
      onAddHolding={addHolding}
      onRemoveHolding={removeHolding}
    />
  );
}
