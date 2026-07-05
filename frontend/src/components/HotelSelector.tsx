import type { Hotel } from "../types/hotel";

interface HotelSelectorProps {
  hotels: Hotel[];
  selectedHotelId: string | undefined;
  onSelect: (hotelId: string) => void;
}

export function HotelSelector({ hotels, selectedHotelId, onSelect }: HotelSelectorProps) {
  return (
    <label className="flex flex-col gap-1 text-sm font-medium text-slate-700">
      Hotel
      <select
        className="rounded-md border border-slate-300 bg-white px-3 py-2 text-base text-slate-900 shadow-sm focus:border-slate-500 focus:outline-none"
        value={selectedHotelId ?? ""}
        onChange={(event) => onSelect(event.target.value)}
      >
        <option value="" disabled>
          Select a hotel
        </option>
        {hotels.map((hotel) => (
          <option key={hotel.id} value={hotel.id}>
            {hotel.name} — {hotel.city}, {hotel.country}
          </option>
        ))}
      </select>
    </label>
  );
}
