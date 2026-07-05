export interface FinancialInsightInput {
  budgetRevenue: number;
  actualRevenue: number;
  occupancyRate: number;
  adr: number;
  revPar: number;
}

export interface FinancialInsight {
  summary: string;
  recommendations: string[];
}
