export interface FinancialRecord {
  id: string;
  hotelId: string;
  month: string;
  budgetRevenue: number;
  actualRevenue: number;
  occupancyRate: number;
  adr: number;
  revPar: number;
  variance: number;
  variancePercentage: number;
  createdAt: string;
  updatedAt: string;
}

export interface FinancialRecordInput {
  month: string;
  budgetRevenue: number;
  actualRevenue: number;
  occupancyRate: number;
  adr: number;
  revPar: number;
}
