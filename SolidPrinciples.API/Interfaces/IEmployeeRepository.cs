
using SolidPrinciples.API.Models;

namespace SolidPrinciples.API.Interfaces;

public interface IEmployeeRepository
{
    IEnumerable<Employee> GetAll();

    Employee? GetById(int id);

    void Add(Employee employee);

    void Update(Employee employee);

    void Delete(int id);
}
