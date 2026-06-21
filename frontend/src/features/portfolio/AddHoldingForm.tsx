import { useState } from 'react';
import type { AddHoldingRequest } from '../../api/types';

interface Props {
  busy: boolean;
  onAdd: (request: AddHoldingRequest) => void;
}

// Adds a position to the current portfolio (ticker + share count).
export function AddHoldingForm({ busy, onAdd }: Props) {
  const [ticker, setTicker] = useState('');
  const [quantity, setQuantity] = useState(1);

  const submit = (event: React.FormEvent) => {
    event.preventDefault();
    onAdd({ ticker: ticker.trim().toUpperCase(), quantity });
    setTicker('');
    setQuantity(1);
  };

  return (
    <form className="add-holding" onSubmit={submit}>
      <input
        aria-label="Ticker"
        placeholder="Ticker (e.g. MSFT)"
        value={ticker}
        onChange={(e) => setTicker(e.target.value)}
        required
      />
      <input
        aria-label="Quantity"
        type="number"
        min={0.000001}
        step="any"
        value={quantity}
        onChange={(e) => setQuantity(Number(e.target.value))}
        required
      />
      <button type="submit" className="primary" disabled={busy || ticker.trim() === ''}>
        Add
      </button>
    </form>
  );
}
