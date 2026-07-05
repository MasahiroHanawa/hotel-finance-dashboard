import { apiRequest } from "./apiClient";
import type { FinancialRecord, FinancialRecordInput } from "../types/financialRecord";

export function fetchFinancialRecords(hotelId: string): Promise<FinancialRecord[]> {
  return apiRequest<FinancialRecord[]>(`/api/hotels/${hotelId}/financial-records`);
}

export function createFinancialRecord(
  hotelId: string,
  input: FinancialRecordInput,
): Promise<FinancialRecord> {
  return apiRequest<FinancialRecord>(`/api/hotels/${hotelId}/financial-records`, {
    method: "POST",
    body: JSON.stringify(input),
  });
}

export function updateFinancialRecord(
  id: string,
  input: FinancialRecordInput,
): Promise<FinancialRecord> {
  return apiRequest<FinancialRecord>(`/api/financial-records/${id}`, {
    method: "PUT",
    body: JSON.stringify(input),
  });
}

export function deleteFinancialRecord(id: string): Promise<void> {
  return apiRequest<void>(`/api/financial-records/${id}`, {
    method: "DELETE",
  });
}
