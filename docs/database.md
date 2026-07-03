# Database Design

## Hotel

| Column    | Type      |
| --------- | --------- |
| Id        | UUID      |
| Name      | TEXT      |
| City      | TEXT      |
| Country   | TEXT      |
| CreatedAt | TIMESTAMP |

---

## FinancialRecord

| Column        | Type      |
| ------------- | --------- |
| Id            | UUID      |
| HotelId       | UUID      |
| Month         | DATE      |
| BudgetRevenue | DECIMAL   |
| ActualRevenue | DECIMAL   |
| OccupancyRate | DECIMAL   |
| Adr           | DECIMAL   |
| RevPar        | DECIMAL   |
| CreatedAt     | TIMESTAMP |
| UpdatedAt     | TIMESTAMP |

---

## Relationships

Hotel (1) → (N) FinancialRecord
