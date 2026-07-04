import { useEffect } from "react";
import { useFinancialInsight } from "../hooks/useFinancialInsight";
import type { FinancialRecord } from "../types/financialRecord";

interface AiInsightPanelProps {
  record: FinancialRecord;
  onClose: () => void;
}

export function AiInsightPanel({ record, onClose }: AiInsightPanelProps) {
  const { mutate, data, isPending, isError, error } = useFinancialInsight();

  useEffect(() => {
    mutate({
      budgetRevenue: record.budgetRevenue,
      actualRevenue: record.actualRevenue,
      occupancyRate: record.occupancyRate,
      adr: record.adr,
      revPar: record.revPar,
    });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [record.id]);

  return (
    <div className="rounded-md border border-slate-200 bg-white p-4 shadow-sm">
      <div className="mb-2 flex items-center justify-between">
        <h3 className="text-sm font-semibold text-slate-900">AI Financial Insight</h3>
        <button onClick={onClose} className="text-xs font-medium text-slate-500 hover:text-slate-700">
          Close
        </button>
      </div>

      {isPending && <p className="text-sm text-slate-500">Generating insight…</p>}

      {isError && (
        <p className="text-sm text-red-600">
          Could not generate an insight: {error instanceof Error ? error.message : "unknown error"}
        </p>
      )}

      {data && (
        <div className="space-y-2">
          <p className="text-sm text-slate-700">{data.summary}</p>
          <ul className="list-disc space-y-1 pl-5 text-sm text-slate-700">
            {data.recommendations.map((recommendation, index) => (
              <li key={index}>{recommendation}</li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
}
