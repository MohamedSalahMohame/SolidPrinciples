using SolidPrinciples.API.Models;
using SolidPrinciples.API.DTOs;

namespace SolidPrinciples.API.Factories;

public class ContractCreator : EmployeeCreator
{
    public override EmployeeType SupportedType
        => EmployeeType.Contract;

    public override Employee CreateEmployee(CreateEmployeeDto dto)
    {
        return new Employee
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Department = dto.Department,
            Type = EmployeeType.Contract,
            ContractAmount = dto.ContractAmount
        };
    }
}