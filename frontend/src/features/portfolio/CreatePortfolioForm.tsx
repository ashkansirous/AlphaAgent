import { useState } from 'react';
import { STRATEGIES, type CreatePortfolioRequest, type StrategyType } from '../../api/types';

interface Props {
  busy: boolean;
  onCreate: (request: CreatePortfolioRequest) => void;
}

// First-run form: name the portfolio, pick a strategy, set starting cash.
export function CreatePortfolioForm({ busy, onCreate }: Props) {
  const [name, setName] = useState('My Portfolio');
  const [strategy, setStrategy] = useState<StrategyType>('Balanced');
  const [startingCash, setStartingCash] = useState(10000);

  const submit = (event: React.FormEvent) => {
    event.preventDefault();
    onCreate({ name: name.trim(), strategy, startingCash });
  };

  return (
    <form className="card" onSubmit={submit}>
      <h2>Create your portfolio</h2>

      <label>
        Name
        <input value={name} onChange={(e) => setName(e.target.value)} required />
      </label>

      <label>
        Strategy
        <select value={strategy} onChange={(e) => setStrategy(e.target.value as StrategyType)}>
          {STRATEGIES.map((option) => (
            <option key={option} value={option}>
              {option}
            </option>
          ))}
        </select>
      </label>

      <label>
        Starting cash (USD)
        <input
          type="number"
          min={1}
          step={100}
          value={startingCash}
          onChange={(e) => setStartingCash(Number(e.target.value))}
          required
        />
      </label>

      <button type="submit" className="primary" disabled={busy || name.trim() === ''}>
        Create portfolio
      </button>
    </form>
  );
}
