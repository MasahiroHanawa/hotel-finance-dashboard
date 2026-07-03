# API Specification

## Hotels

GET /api/hotels

Returns all hotels.

---

GET /api/hotels/{id}

Returns a single hotel.

---

## Financial Records

GET /api/hotels/{hotelId}/financial-records

Returns all financial records.

---

POST /api/hotels/{hotelId}/financial-records

Creates a financial record.

---

PUT /api/financial-records/{id}

Updates a financial record.

---

DELETE /api/financial-records/{id}

Deletes a financial record.

---

## AI

POST /api/ai/financial-insights

Input:

* Budget Revenue
* Actual Revenue
* Occupancy Rate
* ADR
* RevPAR

Output:

* Summary
* Recommendations
