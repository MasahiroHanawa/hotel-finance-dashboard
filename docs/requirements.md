# Functional Requirements

## Hotel Management

The application shall provide a predefined list of hotels.

Each hotel contains:

* Name
* City
* Country

No create, update, or delete functionality is required.

---

## Financial Dashboard

Users can:

* Select a hotel
* View monthly financial data
* Create financial records
* Edit financial records
* Delete financial records

Each record contains:

* Month
* Budget Revenue
* Actual Revenue
* Occupancy Rate
* ADR
* RevPAR

The system shall calculate:

* Revenue variance
* Variance percentage

---

## AI Insights

Users can request AI-generated financial insights.

The AI receives:

* Budget revenue
* Actual revenue
* Occupancy
* ADR
* RevPAR

The response should provide short business-oriented observations and recommendations.

---

## Non-functional Requirements

The application should:

* Run entirely through Docker Compose
* Support local development
* Use PostgreSQL as the database
* Provide REST APIs
* Maintain clear separation between frontend and backend
