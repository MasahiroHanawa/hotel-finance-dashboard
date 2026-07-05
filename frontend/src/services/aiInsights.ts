import { apiRequest } from "./apiClient";
import type { FinancialInsight, FinancialInsightInput } from "../types/financialInsight";

export function fetchFinancialInsight(input: FinancialInsightInput): Promise<FinancialInsight> {
  return apiRequest<FinancialInsight>("/api/ai/financial-insights", {
    method: "POST",
    body: JSON.stringify(input),
  });
}
