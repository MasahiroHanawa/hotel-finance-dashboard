import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import {
  createFinancialRecord,
  deleteFinancialRecord,
  fetchFinancialRecords,
  updateFinancialRecord,
} from "../services/financialRecords";
import type { FinancialRecordInput } from "../types/financialRecord";

function recordsQueryKey(hotelId: string) {
  return ["financial-records", hotelId];
}

export function useFinancialRecords(hotelId: string | undefined) {
  return useQuery({
    queryKey: recordsQueryKey(hotelId ?? ""),
    queryFn: () => fetchFinancialRecords(hotelId!),
    enabled: Boolean(hotelId),
  });
}

export function useCreateFinancialRecord(hotelId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (input: FinancialRecordInput) => createFinancialRecord(hotelId, input),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: recordsQueryKey(hotelId) }),
  });
}

export function useUpdateFinancialRecord(hotelId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, input }: { id: string; input: FinancialRecordInput }) =>
      updateFinancialRecord(id, input),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: recordsQueryKey(hotelId) }),
  });
}

export function useDeleteFinancialRecord(hotelId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => deleteFinancialRecord(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: recordsQueryKey(hotelId) }),
  });
}
