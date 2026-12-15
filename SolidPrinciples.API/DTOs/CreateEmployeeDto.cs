
using SolidPrinciples.API.Models;

namespace SolidPrinciples.API.DTOs;

public class CreateEmployeeDto
{
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public decimal Salary { get; set; }

    public string Department { get; set; } = string.Empty;

    public EmployeeType Type { get; set; }

    public decimal HourlyRate { get; set; }

    public decimal HoursWorked { get; set; }

    public decimal ContractAmount { get; set; }
}
