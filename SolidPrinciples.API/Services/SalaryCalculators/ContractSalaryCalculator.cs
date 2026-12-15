
using SolidPrinciples.API.Interfaces;
using SolidPrinciples.API.Models;

namespace SolidPrinciples.API.Services.SalaryCalculators;

public class ContractSalaryCalculator : ISalaryCalculator
{
    public EmployeeType SupportedType => EmployeeType.Contract;

    public decimal Calculate(Employee employee)
    {
        return employee.ContractAmount;
    }
}
