import { apiRequest } from "./apiClient";
import type { Hotel } from "../types/hotel";

export function fetchHotels(): Promise<Hotel[]> {
  return apiRequest<Hotel[]>("/api/hotels");
}
