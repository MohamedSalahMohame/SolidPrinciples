using SolidPrinciples.API.Models;
using SolidPrinciples.API.DTOs;

namespace SolidPrinciples.API.Factories;

public abstract class EmployeeCreator
{
    public abstract EmployeeType SupportedType { get; }

    public abstract Employee CreateEmployee(CreateEmployeeDto dto);
}