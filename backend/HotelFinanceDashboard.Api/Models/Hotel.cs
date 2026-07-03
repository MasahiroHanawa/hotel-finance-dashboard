namespace HotelFinanceDashboard.Api.Models;

public class Hotel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public List<FinancialRecord> FinancialRecords { get; set; } = [];
}
