
namespace SolidPrinciples.API.Models;

public class Employee
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public decimal Salary { get; set; }

    public string Department { get; set; } = string.Empty;




    public EmployeeType Type { get; set; }

    public decimal HourlyRate { get; set; }

    public decimal HoursWorked { get; set; }

    public decimal ContractAmount { get; set; }


    //Before LSP
    //public virtual decimal CalculateBonus()
    //{
    //    return 1000;
    //}

}
