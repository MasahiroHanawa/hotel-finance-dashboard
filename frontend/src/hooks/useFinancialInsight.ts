import { useMutation } from "@tanstack/react-query";
import { fetchFinancialInsight } from "../services/aiInsights";

export function useFinancialInsight() {
  return useMutation({
    mutationFn: fetchFinancialInsight,
  });
}
