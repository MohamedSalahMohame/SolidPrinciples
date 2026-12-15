using Microsoft.AspNetCore.Mvc;
using SolidPrinciples.API.DTOs;
using SolidPrinciples.API.Factories;
using SolidPrinciples.API.Models;
using SolidPrinciples.API.Services;
namespace SolidPrinciples.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly EmployeeService _employeeService;
    private readonly SalaryCalculationService _salaryCalculationService;
    private readonly IEnumerable<EmployeeCreator> _employeeCreators;

    public EmployeesController(
        EmployeeService employeeService,
        SalaryCalculationService salaryCalculationService,
        IEnumerable<EmployeeCreator> employeeCreators)
    {
        _employeeService = employeeService;
        _salaryCalculationService = salaryCalculationService;
        _employeeCreators = employeeCreators;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var employees = _employeeService.GetAllEmployees();

        return Ok(employees);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var employee = _employeeService.GetEmployeeById(id);

        if (employee is null)
            return NotFound();

        return Ok(employee);
    }

    [HttpPost]
    public IActionResult Create(CreateEmployeeDto dto)
    {
        var creator = _employeeCreators.FirstOrDefault(
            c => c.SupportedType == dto.Type
        );

        if (creator is null)
        {
            return BadRequest("Unsupported employee type.");
        }

        var employee = creator.CreateEmployee(dto);

        _employeeService.CreateEmployee(employee);

        return Ok(employee);
    }

    //[HttpPost]
    //public IActionResult Create(CreateEmployeeDto dto)
    //{
    //    var employee = _employeeFactory.CreateEmployee(dto);

    //    _employeeService.CreateEmployee(employee);

    //    return Ok(employee);
    //}

    //[HttpPost]
    //public IActionResult Create(CreateEmployeeDto dto)
    //{
    //    var employee = new Employee
    //    {
    //        FullName = dto.FullName,
    //        Email = dto.Email,
    //        Salary = dto.Salary,
    //        Department = dto.Department,
    //        Type = dto.Type,
    //        HourlyRate = dto.HourlyRate,
    //        HoursWorked = dto.HoursWorked,
    //        ContractAmount = dto.ContractAmount
    //    };

    //    _employeeService.CreateEmployee(employee);

    //    return Ok(employee);
    //}

    [HttpPut("{id}")]
    public IActionResult Update(int id, CreateEmployeeDto dto)
    {
        var existingEmployee = _employeeService.GetEmployeeById(id);

        if (existingEmployee is null)
            return NotFound();

        existingEmployee.FullName = dto.FullName;
        existingEmployee.Email = dto.Email;
        existingEmployee.Salary = dto.Salary;
        existingEmployee.Department = dto.Department;

        _employeeService.UpdateEmployee(existingEmployee);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var employee = _employeeService.GetEmployeeById(id);

        if (employee is null)
            return NotFound();

        _employeeService.DeleteEmployee(id);

        return NoContent();
    }





    [HttpGet("{id}/salary")]
    public IActionResult CalculateSalary(int id)
    {
        var employee = _employeeService.GetEmployeeById(id);

        if (employee is null)
            return NotFound("Employee not found.");

        var salary = _salaryCalculationService.CalculateSalary(employee);

        return Ok(new
        {
            employee.Id,
            employee.FullName,
            employee.Type,
            CalculatedSalary = salary
        });
    }

}



