import { useQuery } from "@tanstack/react-query";
import { fetchHotels } from "../services/hotels";

export function useHotels() {
  return useQuery({
    queryKey: ["hotels"],
    queryFn: fetchHotels,
  });
}
