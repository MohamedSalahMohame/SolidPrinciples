
using SolidPrinciples.API.Interfaces;
using SolidPrinciples.API.Models;

namespace SolidPrinciples.API.Services.SalaryCalculators;

public class PartTimeSalaryCalculator : ISalaryCalculator
{
    public EmployeeType SupportedType => EmployeeType.PartTime;

    public decimal Calculate(Employee employee)
    {
        return employee.HourlyRate * employee.HoursWorked;
    }
}
