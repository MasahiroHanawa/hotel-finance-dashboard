using HotelFinanceDashboard.Api.Models;

namespace HotelFinanceDashboard.Api.Data;

public static class SeedData
{
    private static readonly DateTime SeedTimestamp = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static readonly Hotel[] Hotels =
    [
        new Hotel
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Grand Plaza Hotel",
            City = "New York",
            Country = "United States",
            CreatedAt = SeedTimestamp
        },
        new Hotel
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Ocean View Resort",
            City = "Barcelona",
            Country = "Spain",
            CreatedAt = SeedTimestamp
        },
        new Hotel
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "Mountain Lodge",
            City = "Zurich",
            Country = "Switzerland",
            CreatedAt = SeedTimestamp
        }
    ];
}
