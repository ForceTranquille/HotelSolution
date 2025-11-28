using Hotel.Application.Interfaces;

namespace Hotel.Application.Services;

public class ReportService : IReportService
{
    private readonly IPaymentRepository _paymentRepo;
    public ReportService(IPaymentRepository paymentRepo)
    {
        _paymentRepo = paymentRepo;
    }

    public async Task<decimal> GetMonthlyRevenueAsync(int year, int month)
    {
        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1);
        var payments = await _paymentRepo.GetPaymentsByDateRangeAsync(start, end);
        return payments.Sum(p => p.Amount);
    }
}
