import { useState, type FormEvent } from "react";
import type { FinancialRecord, FinancialRecordInput } from "../types/financialRecord";

interface FinancialRecordFormProps {
  initialRecord?: FinancialRecord;
  onSubmit: (input: FinancialRecordInput) => void;
  onCancel: () => void;
  isSubmitting: boolean;
}

function toMonthInputValue(month: string | undefined): string {
  return month ? month.slice(0, 7) : "";
}

function toMonthDate(monthInputValue: string): string {
  return `${monthInputValue}-01`;
}

export function FinancialRecordForm({
  initialRecord,
  onSubmit,
  onCancel,
  isSubmitting,
}: FinancialRecordFormProps) {
  const [month, setMonth] = useState(toMonthInputValue(initialRecord?.month));
  const [budgetRevenue, setBudgetRevenue] = useState(initialRecord?.budgetRevenue.toString() ?? "");
  const [actualRevenue, setActualRevenue] = useState(initialRecord?.actualRevenue.toString() ?? "");
  const [occupancyRate, setOccupancyRate] = useState(initialRecord?.occupancyRate.toString() ?? "");
  const [adr, setAdr] = useState(initialRecord?.adr.toString() ?? "");
  const [revPar, setRevPar] = useState(initialRecord?.revPar.toString() ?? "");

  function handleSubmit(event: FormEvent) {
    event.preventDefault();
    onSubmit({
      month: toMonthDate(month),
      budgetRevenue: Number(budgetRevenue),
      actualRevenue: Number(actualRevenue),
      occupancyRate: Number(occupancyRate),
      adr: Number(adr),
      revPar: Number(revPar),
    });
  }

  return (
    <form onSubmit={handleSubmit} className="grid grid-cols-2 gap-3 rounded-md border border-slate-200 bg-slate-50 p-4">
      <label className="flex flex-col gap-1 text-sm font-medium text-slate-700">
        Month
        <input
          type="month"
          required
          value={month}
          onChange={(event) => setMonth(event.target.value)}
          className="rounded-md border border-slate-300 px-2 py-1"
        />
      </label>
      <label className="flex flex-col gap-1 text-sm font-medium text-slate-700">
        Budget Revenue
        <input
          type="number"
          min="0"
          step="0.01"
          required
          value={budgetRevenue}
          onChange={(event) => setBudgetRevenue(event.target.value)}
          className="rounded-md border border-slate-300 px-2 py-1"
        />
      </label>
      <label className="flex flex-col gap-1 text-sm font-medium text-slate-700">
        Actual Revenue
        <input
          type="number"
          min="0"
          step="0.01"
          required
          value={actualRevenue}
          onChange={(event) => setActualRevenue(event.target.value)}
          className="rounded-md border border-slate-300 px-2 py-1"
        />
      </label>
      <label className="flex flex-col gap-1 text-sm font-medium text-slate-700">
        Occupancy Rate (%)
        <input
          type="number"
          min="0"
          max="100"
          step="0.1"
          required
          value={occupancyRate}
          onChange={(event) => setOccupancyRate(event.target.value)}
          className="rounded-md border border-slate-300 px-2 py-1"
        />
      </label>
      <label className="flex flex-col gap-1 text-sm font-medium text-slate-700">
        ADR
        <input
          type="number"
          min="0"
          step="0.01"
          required
          value={adr}
          onChange={(event) => setAdr(event.target.value)}
          className="rounded-md border border-slate-300 px-2 py-1"
        />
      </label>
      <label className="flex flex-col gap-1 text-sm font-medium text-slate-700">
        RevPAR
        <input
          type="number"
          min="0"
          step="0.01"
          required
          value={revPar}
          onChange={(event) => setRevPar(event.target.value)}
          className="rounded-md border border-slate-300 px-2 py-1"
        />
      </label>
      <div className="col-span-2 flex gap-2">
        <button
          type="submit"
          disabled={isSubmitting}
          className="rounded-md bg-slate-900 px-4 py-2 text-sm font-medium text-white disabled:opacity-50"
        >
          {initialRecord ? "Save changes" : "Add record"}
        </button>
        <button
          type="button"
          onClick={onCancel}
          className="rounded-md border border-slate-300 px-4 py-2 text-sm font-medium text-slate-700"
        >
          Cancel
        </button>
      </div>
    </form>
  );
}
