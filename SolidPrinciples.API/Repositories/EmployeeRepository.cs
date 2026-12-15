
using SolidPrinciples.API.Interfaces;
using SolidPrinciples.API.Models;

namespace SolidPrinciples.API.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly List<Employee> _employees = new();

    public IEnumerable<Employee> GetAll()
    {
        return _employees;
    }

    public Employee? GetById(int id)
    {
        return _employees.FirstOrDefault(e => e.Id == id);
    }

    public void Add(Employee employee)
    {
        employee.Id = _employees.Count + 1;
        _employees.Add(employee);
    }

    public void Update(Employee employee)
    {
        var existingEmployee = GetById(employee.Id);

        if (existingEmployee is null)
            return;

        existingEmployee.FullName = employee.FullName;
        existingEmployee.Email = employee.Email;
        existingEmployee.Salary = employee.Salary;
        existingEmployee.Department = employee.Department;
    }

    public void Delete(int id)
    {
        var employee = GetById(id);

        if (employee is not null)
            _employees.Remove(employee);
    }
}
