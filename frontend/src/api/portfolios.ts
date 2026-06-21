import { getJson, sendJson } from './client';
import type { AddHoldingRequest, CreatePortfolioRequest, Portfolio } from './types';

export function listPortfolios(signal?: AbortSignal): Promise<Portfolio[]> {
  return getJson<Portfolio[]>('/portfolios', signal);
}

export function createPortfolio(request: CreatePortfolioRequest): Promise<Portfolio> {
  return sendJson<Portfolio>('POST', '/portfolios', request);
}

export function addHolding(portfolioId: string, request: AddHoldingRequest): Promise<Portfolio> {
  return sendJson<Portfolio>('POST', `/portfolios/${portfolioId}/holdings`, request);
}

export function removeHolding(portfolioId: string, ticker: string): Promise<Portfolio> {
  return sendJson<Portfolio>('DELETE', `/portfolios/${portfolioId}/holdings/${ticker}`);
}
