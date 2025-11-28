namespace Hotel.Domain.Entities;

public class Employee
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = null!;
    public string Role { get; set; } = null!;
    public string? SSN { get; set; } // sensitive data

    public List<PayrollRecord> Payroll { get; set; } = new();
}
