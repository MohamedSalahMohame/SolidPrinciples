
using SolidPrinciples.API.Interfaces;
using SolidPrinciples.API.Models;

namespace SolidPrinciples.API.Services.SalaryCalculators;

public class FullTimeSalaryCalculator : ISalaryCalculator
{
    public EmployeeType SupportedType => EmployeeType.FullTime;

    public decimal Calculate(Employee employee)
    {
        return employee.Salary;
    }
}
