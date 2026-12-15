
using SolidPrinciples.API.Models;

namespace SolidPrinciples.API.Interfaces;

public interface ISalaryCalculator
{
    EmployeeType SupportedType { get; }

    decimal Calculate(Employee employee);
}
