# SolidPrinciples.API

A learning project built with **C# and ASP.NET Core Web API** to practice the five SOLID principles and apply design patterns in a practical backend application.

The project focuses on writing maintainable, loosely coupled, and extensible code by separating responsibilities and depending on abstractions.

## Project Goals

- Understand and apply the five SOLID principles.
- Practice abstraction, interfaces, and polymorphism.
- Use Dependency Injection to manage dependencies.
- Separate employee creation from business operations.
- Implement different salary calculation algorithms.
- Understand how design patterns improve code organization and extensibility.

## Technologies

- C#
- ASP.NET Core Web API
- Dependency Injection
- Swagger / OpenAPI

## SOLID Principles

### 1. Single Responsibility Principle (SRP)

Each class has a specific responsibility and a clear reason to change.

Examples:

- `EmployeeService`: Handles employee-related business operations.
- `EmployeeRepository`: Handles employee data operations.
- `EmailService`: Handles sending emails.
- `SalaryCalculationService`: Coordinates the salary calculation process.
- Individual salary calculators: Handle the calculation logic for specific employee types.

This separation makes the application easier to maintain, test, and extend.

### 2. Open/Closed Principle (OCP)

The salary calculation system is designed to support new calculation strategies without modifying the existing `SalaryCalculationService`.

The `ISalaryCalculator` interface defines a common contract, while concrete classes implement the calculation logic:

- `FullTimeSalaryCalculator`
- `PartTimeSalaryCalculator`
- `ContractSalaryCalculator`

To introduce another salary calculation type, a new implementation can be added and registered in the Dependency Injection container.

### 3. Liskov Substitution Principle (LSP)

The project uses the `IBonusEligible` interface to represent employees who are eligible for bonuses.

`FullTimeEmployee` implements this interface, while `InternEmployee` does not.

`BonusService` accepts `IBonusEligible` rather than the general `Employee` type. This ensures that the service receives objects that support the required bonus behavior.

### 4. Interface Segregation Principle (ISP)

The project uses a focused interface:

`IBonusEligible`

It contains the bonus-related functionality instead of forcing every employee type to implement a method that may not apply to it.

This keeps interfaces small and specific to the capabilities they represent.

### 5. Dependency Inversion Principle (DIP)

High-level services depend on abstractions rather than concrete implementations.

Examples:

- `EmployeeService` depends on `IEmployeeRepository` and `IEmailService`.
- `SalaryCalculationService` depends on `ISalaryCalculator` implementations.

The ASP.NET Core Dependency Injection container provides the concrete implementations at runtime.

This reduces coupling and makes implementations easier to replace.

---

## Design Patterns

### 1. Strategy Pattern

The Strategy Pattern is used to encapsulate different salary calculation algorithms behind a common interface.

**Interface:**

`ISalaryCalculator`

It defines:

- `SupportedType`
- `Calculate(Employee employee)`

**Concrete Strategies:**

- `FullTimeSalaryCalculator`
- `PartTimeSalaryCalculator`
- `ContractSalaryCalculator`

**How it works:**

1. The application registers all `ISalaryCalculator` implementations in `Program.cs`.
2. ASP.NET Core injects them into `SalaryCalculationService` as `IEnumerable<ISalaryCalculator>`.
3. When salary calculation is requested, the service searches for the calculator whose `SupportedType` matches the employee's type.
4. The selected object is assigned to the `calculator` variable.
5. Calling `calculator.Calculate(employee)` executes the implementation belonging to the actual concrete calculator object through runtime polymorphism.

**Key idea:**

Each calculator contains its own salary calculation algorithm, while `SalaryCalculationService` coordinates the process without needing to know the details of every formula.

### 2. Factory Method Pattern

The Factory Method Pattern is used to separate employee object creation from the controller.

**Abstract Creator:**

`EmployeeCreator`

It defines:

- `SupportedType`
- `CreateEmployee(CreateEmployeeDto dto)`

**Concrete Creators:**

- `FullTimeCreator`
- `PartTimeCreator`
- `ContractCreator`

**How it works:**

1. The controller receives a `CreateEmployeeDto`.
2. It identifies the appropriate creator using `SupportedType`.
3. It calls `CreateEmployee(dto)` on the selected creator.
4. Polymorphism executes the corresponding creation implementation.
5. The resulting `Employee` object is passed to `EmployeeService`.

Each creator is responsible for constructing and preparing an employee object of its corresponding type.

**Key idea:**

Factory Method separates the object creation process from the rest of the application flow.

---

## Project Structure

The main project components are organized as follows:

```text
SolidPrinciples.API/
│
├── Controllers/
│   └── EmployeesController.cs
│
├── DTOs/
│   ├── CreateEmployeeDto.cs
│   └── EmployeeDto.cs
│
├── EmployeeFactory/
│   ├── EmployeeCreator.cs
│   ├── FullTimeCreator.cs
│   ├── PartTimeCreator.cs
│   └── ContractCreator.cs
│
├── Interfaces/
│   ├── IBonusEligible.cs
│   ├── IEmailService.cs
│   ├── IEmployeeRepository.cs
│   └── ISalaryCalculator.cs
│
├── Models/
│   ├── Employee.cs
│   ├── EmployeeType.cs
│   ├── FullTimeEmployee.cs
│   └── InternEmployee.cs
│
├── Repositories/
│   └── EmployeeRepository.cs
│
├── Services/
│   ├── SalaryCalculators/
│   │   ├── FullTimeSalaryCalculator.cs
│   │   ├── PartTimeSalaryCalculator.cs
│   │   └── ContractSalaryCalculator.cs
│   │
│   ├── BonusService.cs
│   ├── EmailService.cs
│   ├── EmployeeService.cs
│   └── SalaryCalculationService.cs
│
└── Program.cs
```

## Dependency Injection Configuration

The project registers its services, salary strategies, and employee creators in `Program.cs`.

Example:

```csharp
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
```

The application also registers `IEmployeeRepository` with `EmployeeRepository`.

## Application Flow

### Employee Creation

```text
HTTP Request
     |
     v
EmployeesController
     |
     v
Select the appropriate EmployeeCreator
     |
     v
CreateEmployee(dto)
     |
     v
Employee Object
     |
     v
EmployeeService
     |
     +------> EmployeeRepository
     |
     +------> EmailService
```

### Salary Calculation

```text
Employee
   |
   v
SalaryCalculationService
   |
   v
Find matching ISalaryCalculator
   |
   v
Selected Calculator
   |
   v
Calculate(Employee)
   |
   v
Calculated Salary
```

## Running the Project

1. Clone the repository:

```bash
git clone YOUR_REPOSITORY_URL
```

2. Open the solution in Visual Studio.

3. Restore NuGet packages if required.

4. Build the project.

5. Run the application using Visual Studio or the .NET CLI:

```bash
dotnet run
```

6. Open the Swagger UI in your browser using the HTTPS address displayed by the application, followed by `/swagger`.

## What I Learned

Through this project, I practiced:

- Applying SOLID principles to real classes and services.
- Understanding the difference between abstractions and implementations.
- Following object references and data flow across application layers.
- Using Dependency Injection to provide multiple implementations of an interface.
- Understanding runtime polymorphism.
- Separating object creation from business logic.
- Applying Strategy and Factory Method patterns to different responsibilities.

## Future Improvements

- Add automated unit tests.
- Improve validation and error handling.
- Extend the employee types and their salary calculation strategies.
- Review persistence and repository implementation.
- Refine the factory selection flow as the application grows.

---

**This project is part of my journey toward becoming a stronger .NET Backend Developer.**
