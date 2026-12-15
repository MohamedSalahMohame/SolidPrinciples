using SolidPrinciples.API.Models;
using SolidPrinciples.API.DTOs;

namespace SolidPrinciples.API.Factories;

public class FullTimeCreator : EmployeeCreator
{
    public override EmployeeType SupportedType
        => EmployeeType.FullTime;

    public override Employee CreateEmployee(CreateEmployeeDto dto)
    {
        return new Employee
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Department = dto.Department,
            Type = EmployeeType.FullTime,
            Salary = dto.Salary
        };
    }
}