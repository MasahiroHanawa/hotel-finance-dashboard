using HotelFinanceDashboard.Api.Data;
using HotelFinanceDashboard.Api.DTOs;
using HotelFinanceDashboard.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelFinanceDashboard.Api.Services;

public class FinancialRecordService(AppDbContext context) : IFinancialRecordService
{
    public async Task<List<FinancialRecordDto>> GetByHotelIdAsync(Guid hotelId)
    {
        var records = await context.FinancialRecords
            .Where(r => r.HotelId == hotelId)
            .OrderBy(r => r.Month)
            .ToListAsync();

        return records.Select(ToDto).ToList();
    }

    public async Task<FinancialRecordDto> CreateAsync(Guid hotelId, FinancialRecordRequest request)
    {
        var now = DateTime.UtcNow;
        var record = new FinancialRecord
        {
            Id = Guid.NewGuid(),
            HotelId = hotelId,
            Month = request.Month,
            BudgetRevenue = request.BudgetRevenue,
            ActualRevenue = request.ActualRevenue,
            OccupancyRate = request.OccupancyRate,
            Adr = request.Adr,
            RevPar = request.RevPar,
            CreatedAt = now,
            UpdatedAt = now
        };

        context.FinancialRecords.Add(record);
        await context.SaveChangesAsync();

        return ToDto(record);
    }

    public async Task<FinancialRecordDto?> UpdateAsync(Guid id, FinancialRecordRequest request)
    {
        var record = await context.FinancialRecords.FindAsync(id);
        if (record is null)
        {
            return null;
        }

        record.Month = request.Month;
        record.BudgetRevenue = request.BudgetRevenue;
        record.ActualRevenue = request.ActualRevenue;
        record.OccupancyRate = request.OccupancyRate;
        record.Adr = request.Adr;
        record.RevPar = request.RevPar;
        record.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return ToDto(record);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var record = await context.FinancialRecords.FindAsync(id);
        if (record is null)
        {
            return false;
        }

        context.FinancialRecords.Remove(record);
        await context.SaveChangesAsync();
        return true;
    }

    private static FinancialRecordDto ToDto(FinancialRecord record)
    {
        var (variance, variancePercentage) = FinancialMetricsCalculator.CalculateVariance(record.BudgetRevenue, record.ActualRevenue);

        return new FinancialRecordDto(
            record.Id,
            record.HotelId,
            record.Month,
            record.BudgetRevenue,
            record.ActualRevenue,
            record.OccupancyRate,
            record.Adr,
            record.RevPar,
            variance,
            variancePercentage,
            record.CreatedAt,
            record.UpdatedAt);
    }
}
