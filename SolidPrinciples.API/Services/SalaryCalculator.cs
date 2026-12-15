
using SolidPrinciples.API.Interfaces;
using SolidPrinciples.API.Models;

namespace SolidPrinciples.API.Services;

public class SalaryCalculationService
{
    private readonly IEnumerable<ISalaryCalculator> _calculators;

    public SalaryCalculationService(
        IEnumerable<ISalaryCalculator> calculators)
    {
        _calculators = calculators;
    }

    public decimal CalculateSalary(Employee employee)
    {
        var calculator = _calculators.FirstOrDefault(
            c => c.SupportedType == employee.Type
        );

        if (calculator is null)
        {
            throw new NotSupportedException(
                $"No calculator found for {employee.Type}"
            );
        }

        return calculator.Calculate(employee);
    }
}
