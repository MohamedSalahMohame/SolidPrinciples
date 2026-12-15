
using SolidPrinciples.API.Factories;
using SolidPrinciples.API.Interfaces;
using SolidPrinciples.API.Models;
using SolidPrinciples.API.Repositories;
using SolidPrinciples.API.Services;
using SolidPrinciples.API.Services.SalaryCalculators;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IEmployeeRepository, EmployeeRepository>();

builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<IEmailService, EmailService>();


builder.Services.AddScoped<
    ISalaryCalculator,
    FullTimeSalaryCalculator>();

builder.Services.AddScoped<
    ISalaryCalculator,
    PartTimeSalaryCalculator>();

builder.Services.AddScoped<
    ISalaryCalculator,
    ContractSalaryCalculator>();

builder.Services.AddScoped<SalaryCalculationService>();
builder.Services.AddScoped<EmployeeCreator, FullTimeCreator>();
builder.Services.AddScoped<EmployeeCreator, PartTimeCreator>();
builder.Services.AddScoped<EmployeeCreator, ContractCreator>();
// When we used simple factory  builder.Services.AddScoped<EmployeeFactory>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


var bonusService = new BonusService();

var fullTimeEmployee = new FullTimeEmployee();

var bonus = bonusService.ProcessBonus(fullTimeEmployee);

Console.WriteLine(bonus);

//var internEmployee = new InternEmployee();

//bonusService.ProcessBonus(internEmployee);




//Before LSP

//var bonusService = new BonusService();

//Employee employee = new Employee();

//Employee intern = new InternEmployee();

//Console.WriteLine(bonusService.ProcessBonus(employee));

//Console.WriteLine(bonusService.ProcessBonus(intern));
//Exception It throws a `NotSupportedException` because the actual `InternEmployee` object executes the version of the function that contains the `throw` statement.
app.Run();


//1 Single Responsiblity peinsiple 
/*
 Our project applies the **Single Responsibility Principle (SRP)**
by ensuring that each class has only one responsibility and one
reason to change. For example, `EmployeeService` handles 
employee-related business operations, `EmployeeRepository` is
responsible for managing employee data, and `EmailService` handles 
sending emails. Similarly, `SalaryCalculationService` manages the 
salary calculation process, while individual salary calculators handle
the specific calculation logic for each employee type. This separation
of responsibilities makes our code easier to maintain, test, and 
modify.
 */



//2 Open Closedm Principal
/*
 Our project applies the **Open/Closed Principle (OCP)** by allowing
new functionality to be added without modifying existing code. For 
example, in `SalaryCalculationService`, we use the `ISalaryCalculator`
interface to support different salary calculation strategies, such as 
`FullTimeSalaryCalculator`, `PartTimeSalaryCalculator`, and 
`ContractSalaryCalculator`. When we need to support a new employee 
type, we can create a new calculator that implements 
`ISalaryCalculator` and register it in `Program.cs` without changing
the existing `SalaryCalculationService`. This makes our system easier
to extend, maintain, and scale.
 */

/*
 # **Understanding How the Salary Calculation System Works**

1. **Dependency Injection (DI):** In `Program.cs`, we register all classes that implement `ISalaryCalculator`. ASP.NET Core injects these implementations into `SalaryCalculationService` as an `IEnumerable<ISalaryCalculator>`.
2. **The Collection:** The `_calculators` field stores references to all registered calculator objects, such as:
   - `FullTimeSalaryCalculator`
   - `PartTimeSalaryCalculator`
   - `ContractSalaryCalculator`
3. **The Interface:** `ISalaryCalculator` defines a common contract that every calculator must implement:
   - `SupportedType`
   - `Calculate(Employee employee)`
4. **The Selection Process:** When `CalculateSalary(employee)` is called, `FirstOrDefault()` searches the collection for a calculator whose `SupportedType` matches `employee.Type`.
5. **The Matching Object:** The matching calculator object is returned and assigned to the `calculator` variable.
6. **Polymorphism:** When we execute:
   ```
   calculator.Calculate(employee);
   ```
   C# calls the `Calculate()` implementation belonging to the actual object referenced by `calculator`.

   For example, if the matching object is `PartTimeSalaryCalculator`, its `Calculate()` method will execute.

**The key idea:** The interface provides a common contract, DI provides the objects, `FirstOrDefault()` selects the appropriate object, and polymorphism determines which implementation runs.
 
 
 
 
 ### **The Key Takeaways**

- `FirstOrDefault()` determines **which object we need**.
- The `=` operator assigns a reference to that object to the `calculator` variable.
- `Polymorphism` ensures that calling `Calculate()` executes **the implementation belonging to the actual Concrete Class referenced by the variable**.
 
 
 
 */






//3 LSP
/*codes of it is "//Before LSP" in this chat "
 Our project applies the **Liskov Substitution Principle (LSP)** 
by ensuring that derived classes can be used in place of their base 
class without breaking the expected behavior. Initially, passing an 
`InternEmployee` object to `BonusService` caused a
`NotSupportedException` because the intern was not eligible 
for bonuses. We improved the design by introducing the
`IBonusEligible` interface and making only `FullTimeEmployee`
implement it. Now, `BonusService` accepts `IBonusEligible` instead
of the general `Employee` class, ensuring that only eligible 
employees can be passed to the bonus processing method. This prevents
unexpected exceptions and maintains the correctness of the system.
 
 
 
 */



//4 ISP

/*
 Our project applies the **Interface Segregation Principle (ISP)** by creating a small, specialized interface called `IBonusEligible`, which contains only the `CalculateBonus()` method instead of placing this functionality in a general interface that all employees must implement.

`FullTimeEmployee` implements `IBonusEligible` because it is eligible for bonuses, while `InternEmployee` does not implement it because it does not need this functionality.

Additionally, `BonusService` depends on the `IBonusEligible` interface rather than the base `Employee` class. This allows it to process bonuses only for eligible employees without being coupled to other employee types.

**Therefore, we achieve ISP by ensuring that no class is forced to implement methods it does not need, and each interface has a specific and clearly defined responsibility.**
 
 */


//5 DIP
/*
 Our project applies the **Dependency Inversion
Principle (DIP)** by making high-level services
depend on abstractions (Interfaces) rather than 
concrete implementations. For example, `EmployeeService`
depends on `IEmployeeRepository` and `IEmailService` 
instead of directly depending on `EmployeeRepository`
and `EmailService`. Similarly, `SalaryCalculationService`
depends on `ISalaryCalculator` and receives multiple implementations
through Dependency Injection. The `Program.cs` file configures the 
Dependency Injection container to provide the appropriate 
implementations. This makes our system loosely coupled, easier to
maintain, and more flexible because we can replace implementations 
without modifying the high-level services.
 
 */