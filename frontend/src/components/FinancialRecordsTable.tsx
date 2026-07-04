import type { FinancialRecord } from "../types/financialRecord";

interface FinancialRecordsTableProps {
  records: FinancialRecord[];
  onEdit: (record: FinancialRecord) => void;
  onDelete: (id: string) => void;
  onRequestInsight: (record: FinancialRecord) => void;
}

const currencyFormatter = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
  maximumFractionDigits: 0,
});

function formatMonth(month: string): string {
  return new Date(`${month}T00:00:00`).toLocaleDateString("en-US", {
    year: "numeric",
    month: "short",
  });
}

export function FinancialRecordsTable({
  records,
  onEdit,
  onDelete,
  onRequestInsight,
}: FinancialRecordsTableProps) {
  if (records.length === 0) {
    return <p className="text-sm text-slate-500">No financial records yet for this hotel.</p>;
  }

  return (
    <div className="overflow-x-auto rounded-md border border-slate-200">
      <table className="min-w-full divide-y divide-slate-200 text-sm">
        <thead className="bg-slate-50 text-left text-xs font-semibold uppercase tracking-wide text-slate-500">
          <tr>
            <th className="px-3 py-2">Month</th>
            <th className="px-3 py-2">Budget</th>
            <th className="px-3 py-2">Actual</th>
            <th className="px-3 py-2">Variance</th>
            <th className="px-3 py-2">Occupancy</th>
            <th className="px-3 py-2">ADR</th>
            <th className="px-3 py-2">RevPAR</th>
            <th className="px-3 py-2" />
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {records.map((record) => (
            <tr key={record.id}>
              <td className="whitespace-nowrap px-3 py-2 font-medium text-slate-900">
                {formatMonth(record.month)}
              </td>
              <td className="whitespace-nowrap px-3 py-2">{currencyFormatter.format(record.budgetRevenue)}</td>
              <td className="whitespace-nowrap px-3 py-2">{currencyFormatter.format(record.actualRevenue)}</td>
              <td
                className={`whitespace-nowrap px-3 py-2 font-medium ${
                  record.variance >= 0 ? "text-emerald-600" : "text-red-600"
                }`}
              >
                {record.variancePercentage.toFixed(1)}%
              </td>
              <td className="whitespace-nowrap px-3 py-2">{record.occupancyRate.toFixed(1)}%</td>
              <td className="whitespace-nowrap px-3 py-2">{currencyFormatter.format(record.adr)}</td>
              <td className="whitespace-nowrap px-3 py-2">{currencyFormatter.format(record.revPar)}</td>
              <td className="whitespace-nowrap px-3 py-2 text-right">
                <div className="flex justify-end gap-2">
                  <button
                    onClick={() => onRequestInsight(record)}
                    className="rounded-md border border-slate-300 px-2 py-1 text-xs font-medium text-slate-700 hover:bg-slate-50"
                  >
                    Insights
                  </button>
                  <button
                    onClick={() => onEdit(record)}
                    className="rounded-md border border-slate-300 px-2 py-1 text-xs font-medium text-slate-700 hover:bg-slate-50"
                  >
                    Edit
                  </button>
                  <button
                    onClick={() => onDelete(record.id)}
                    className="rounded-md border border-red-200 px-2 py-1 text-xs font-medium text-red-600 hover:bg-red-50"
                  >
                    Delete
                  </button>
                </div>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
