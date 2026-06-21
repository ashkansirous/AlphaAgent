import { useCallback, useEffect, useState } from 'react';
import {
  addHolding as addHoldingApi,
  createPortfolio as createPortfolioApi,
  listPortfolios,
  removeHolding as removeHoldingApi,
} from '../../api/portfolios';
import type { AddHoldingRequest, CreatePortfolioRequest, Portfolio } from '../../api/types';

export type PortfolioState =
  | { status: 'loading' }
  | { status: 'ready'; portfolio: Portfolio | null }
  | { status: 'error'; message: string };

export interface UsePortfolio {
  state: PortfolioState;
  busy: boolean;
  create: (request: CreatePortfolioRequest) => Promise<void>;
  addHolding: (request: AddHoldingRequest) => Promise<void>;
  removeHolding: (ticker: string) => Promise<void>;
}

// Slice 1 gives each user a single portfolio; we surface the first one and the
// actions that mutate it, refetched optimistically from each response.
export function usePortfolio(): UsePortfolio {
  const [state, setState] = useState<PortfolioState>({ status: 'loading' });
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    const controller = new AbortController();
    listPortfolios(controller.signal)
      .then((portfolios) => setState({ status: 'ready', portfolio: portfolios[0] ?? null }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return;
        setState({ status: 'error', message: messageOf(error) });
      });
    return () => controller.abort();
  }, []);

  const run = useCallback(async (action: () => Promise<Portfolio>) => {
    setBusy(true);
    try {
      const portfolio = await action();
      setState({ status: 'ready', portfolio });
    } finally {
      setBusy(false);
    }
  }, []);

  const create = useCallback(
    (request: CreatePortfolioRequest) => run(() => createPortfolioApi(request)),
    [run],
  );

  const addHolding = useCallback(
    (request: AddHoldingRequest) => run(() => withPortfolio(state, (id) => addHoldingApi(id, request))),
    [run, state],
  );

  const removeHolding = useCallback(
    (ticker: string) => run(() => withPortfolio(state, (id) => removeHoldingApi(id, ticker))),
    [run, state],
  );

  return { state, busy, create, addHolding, removeHolding };
}

function withPortfolio(state: PortfolioState, action: (portfolioId: string) => Promise<Portfolio>): Promise<Portfolio> {
  if (state.status !== 'ready' || state.portfolio === null) {
    return Promise.reject(new Error('No portfolio is loaded.'));
  }
  return action(state.portfolio.id);
}

function messageOf(error: unknown): string {
  return error instanceof Error ? error.message : 'Unknown error';
}
