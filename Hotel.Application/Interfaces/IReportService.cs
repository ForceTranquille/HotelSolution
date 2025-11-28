namespace Hotel.Application.Interfaces;

public interface IReportService
{
    Task<decimal> GetMonthlyRevenueAsync(int year, int month);
}
