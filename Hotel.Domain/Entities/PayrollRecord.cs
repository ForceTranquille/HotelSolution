namespace Hotel.Domain.Entities;

public class PayrollRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }

    public decimal HoursWorked { get; set; }
    public decimal HourlyRate { get; set; }

    public decimal GrossAmount => HoursWorked * HourlyRate;
}
