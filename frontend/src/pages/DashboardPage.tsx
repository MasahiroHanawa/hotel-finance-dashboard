import { useState } from "react";
import { HotelSelector } from "../components/HotelSelector";
import { FinancialRecordsTable } from "../components/FinancialRecordsTable";
import { FinancialRecordForm } from "../components/FinancialRecordForm";
import { AiInsightPanel } from "../components/AiInsightPanel";
import { useHotels } from "../hooks/useHotels";
import {
  useCreateFinancialRecord,
  useDeleteFinancialRecord,
  useFinancialRecords,
  useUpdateFinancialRecord,
} from "../hooks/useFinancialRecords";
import type { FinancialRecord, FinancialRecordInput } from "../types/financialRecord";

type FormMode = { kind: "closed" } | { kind: "create" } | { kind: "edit"; record: FinancialRecord };

export function DashboardPage() {
  const { data: hotels, isLoading: hotelsLoading } = useHotels();
  const [selectedHotelId, setSelectedHotelId] = useState<string | undefined>(undefined);
  const [formMode, setFormMode] = useState<FormMode>({ kind: "closed" });
  const [insightRecord, setInsightRecord] = useState<FinancialRecord | undefined>(undefined);

  const { data: records, isLoading: recordsLoading } = useFinancialRecords(selectedHotelId);
  const createRecord = useCreateFinancialRecord(selectedHotelId ?? "");
  const updateRecord = useUpdateFinancialRecord(selectedHotelId ?? "");
  const deleteRecord = useDeleteFinancialRecord(selectedHotelId ?? "");

  function handleSubmit(input: FinancialRecordInput) {
    if (formMode.kind === "edit") {
      updateRecord.mutate(
        { id: formMode.record.id, input },
        { onSuccess: () => setFormMode({ kind: "closed" }) },
      );
    } else {
      createRecord.mutate(input, { onSuccess: () => setFormMode({ kind: "closed" }) });
    }
  }

  return (
    <div className="mx-auto max-w-5xl space-y-6 p-6">
      <header>
        <h1 className="text-2xl font-semibold text-slate-900">Hotel Finance Dashboard</h1>
        <p className="text-sm text-slate-500">
          Monthly budget vs. actual performance, with AI-generated insights.
        </p>
      </header>

      {hotelsLoading && <p className="text-sm text-slate-500">Loading hotels…</p>}

      {hotels && (
        <HotelSelector
          hotels={hotels}
          selectedHotelId={selectedHotelId}
          onSelect={(hotelId) => {
            setSelectedHotelId(hotelId);
            setFormMode({ kind: "closed" });
            setInsightRecord(undefined);
          }}
        />
      )}

      {selectedHotelId && (
        <section className="space-y-4">
          <div className="flex items-center justify-between">
            <h2 className="text-lg font-medium text-slate-900">Financial Records</h2>
            {formMode.kind === "closed" && (
              <button
                onClick={() => setFormMode({ kind: "create" })}
                className="rounded-md bg-slate-900 px-3 py-1.5 text-sm font-medium text-white"
              >
                Add record
              </button>
            )}
          </div>

          {formMode.kind !== "closed" && (
            <FinancialRecordForm
              initialRecord={formMode.kind === "edit" ? formMode.record : undefined}
              onSubmit={handleSubmit}
              onCancel={() => setFormMode({ kind: "closed" })}
              isSubmitting={createRecord.isPending || updateRecord.isPending}
            />
          )}

          {recordsLoading && <p className="text-sm text-slate-500">Loading financial records…</p>}

          {records && (
            <FinancialRecordsTable
              records={records}
              onEdit={(record) => setFormMode({ kind: "edit", record })}
              onDelete={(id) => deleteRecord.mutate(id)}
              onRequestInsight={(record) => setInsightRecord(record)}
            />
          )}

          {insightRecord && (
            <AiInsightPanel record={insightRecord} onClose={() => setInsightRecord(undefined)} />
          )}
        </section>
      )}
    </div>
  );
}
