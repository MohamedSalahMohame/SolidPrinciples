// When we used simple factory 

//using SolidPrinciples.API.Models;
//using SolidPrinciples.API.DTOs;

//namespace SolidPrinciples.API.Factories;

//public class EmployeeFactory
//{
//    public Employee CreateEmployee(CreateEmployeeDto dto)
//    {
//        var employee = new Employee
//        {
//            FullName = dto.FullName,
//            Email = dto.Email,
//            Department = dto.Department,
//            Type = dto.Type
//        };

//        switch (dto.Type)
//        {
//            case EmployeeType.FullTime:
//                employee.Salary = dto.Salary;
//                break;

//            case EmployeeType.PartTime:
//                employee.HourlyRate = dto.HourlyRate;
//                employee.HoursWorked = dto.HoursWorked;
//                break;

//            case EmployeeType.Contract:
//                employee.ContractAmount = dto.ContractAmount;
//                break;

//            default:
//                throw new NotSupportedException(
//                    $"Employee type {dto.Type} is not supported."
//                );
//        }

//        return employee;
//    }
//}