import type { AddHoldingRequest, Portfolio } from '../../api/types';
import { AddHoldingForm } from './AddHoldingForm';
import { HoldingsTreemap } from './HoldingsTreemap';

interface Props {
  portfolio: Portfolio;
  busy: boolean;
  onAddHolding: (request: AddHoldingRequest) => void;
  onRemoveHolding: (ticker: string) => void;
}

const money = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' });

export function PortfolioView({ portfolio, busy, onAddHolding, onRemoveHolding }: Props) {
  return (
    <section className="portfolio">
      <header className="portfolio-header">
        <div>
          <h2>{portfolio.name}</h2>
          <p className="muted">
            {portfolio.strategy} · starting cash {money.format(portfolio.startingCash)}
          </p>
        </div>
        <p className="total">Holdings value {money.format(portfolio.holdingsValue)}</p>
      </header>

      <HoldingsTreemap holdings={portfolio.holdings} />

      <AddHoldingForm busy={busy} onAdd={onAddHolding} />

      <ul className="holdings">
        {portfolio.holdings.map((holding) => (
          <li key={holding.ticker}>
            <span className="ticker">{holding.ticker}</span>
            <span className="muted">
              {holding.quantity} × {money.format(holding.price)} = {money.format(holding.marketValue)}
            </span>
            <button type="button" disabled={busy} onClick={() => onRemoveHolding(holding.ticker)}>
              Remove
            </button>
          </li>
        ))}
      </ul>
    </section>
  );
}
