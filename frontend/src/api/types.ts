// Mirrors the backend Contracts DTOs (AlphaAgent.Contracts).

export type StrategyType = 'Conservative' | 'Balanced' | 'Aggressive';

export const STRATEGIES: readonly StrategyType[] = ['Conservative', 'Balanced', 'Aggressive'];

export interface CurrentUser {
  id: string;
  email: string;
  displayName: string;
}

export interface Holding {
  ticker: string;
  quantity: number;
  price: number;
  marketValue: number;
}

export interface Portfolio {
  id: string;
  name: string;
  strategy: StrategyType;
  startingCash: number;
  holdingsValue: number;
  holdings: Holding[];
}

export interface CreatePortfolioRequest {
  name: string;
  strategy: StrategyType;
  startingCash: number;
}

export interface AddHoldingRequest {
  ticker: string;
  quantity: number;
}
