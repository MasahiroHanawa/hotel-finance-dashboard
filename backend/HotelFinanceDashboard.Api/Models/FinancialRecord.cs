namespace HotelFinanceDashboard.Api.Models;

public class FinancialRecord
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public Hotel? Hotel { get; set; }

    public DateOnly Month { get; set; }
    public decimal BudgetRevenue { get; set; }
    public decimal ActualRevenue { get; set; }
    public decimal OccupancyRate { get; set; }
    public decimal Adr { get; set; }
    public decimal RevPar { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
