using SolidPrinciples.API.Models;
using SolidPrinciples.API.DTOs;

namespace SolidPrinciples.API.Factories;

public class PartTimeCreator : EmployeeCreator
{
    public override EmployeeType SupportedType
        => EmployeeType.PartTime;

    public override Employee CreateEmployee(CreateEmployeeDto dto)
    {
        return new Employee
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Department = dto.Department,
            Type = EmployeeType.PartTime,
            HourlyRate = dto.HourlyRate,
            HoursWorked = dto.HoursWorked
        };
    }
}