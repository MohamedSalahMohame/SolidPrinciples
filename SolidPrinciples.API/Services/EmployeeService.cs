
using SolidPrinciples.API.Interfaces;
using SolidPrinciples.API.Models;

namespace SolidPrinciples.API.Services;

public class EmployeeService
{
    private readonly IEmployeeRepository _repository;
    private readonly IEmailService _emailService;

    public EmployeeService(
        IEmployeeRepository repository,
        IEmailService emailService)
    {
        _repository = repository;
        _emailService = emailService;
    }

    public IEnumerable<Employee> GetAllEmployees()
    {
        return _repository.GetAll();
    }

    public Employee? GetEmployeeById(int id)
    {
        return _repository.GetById(id);
    }

    public void CreateEmployee(Employee employee)
    {
        _repository.Add(employee);

        _emailService.SendWelcomeEmail(
            employee.Email,
            employee.FullName
        );
    }

    public void UpdateEmployee(Employee employee)
    {
        _repository.Update(employee);
    }

    public void DeleteEmployee(int id)
    {
        _repository.Delete(id);
    }
}
