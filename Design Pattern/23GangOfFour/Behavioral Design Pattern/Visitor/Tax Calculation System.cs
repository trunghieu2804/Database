using System;
namespace VisitorDesignPattern6;

/// <summary>
/// Consider a company with different types of employees, such as Full-time, Part-time, and Interns. 
/// Each type of employee has a different method of tax calculation based on their earnings and benefits. 
/// Instead of each employee determining their own tax, we can have visitors compute the tax based on their type.
/// </summary>

// Element Interface
public interface IEmployee
{
    decimal Salary { get; set; }
    void Accept(IEmployeeVisitor visitor);
}

// Concrete Elements
public class FullTimeEmployee : IEmployee
{
    public decimal Salary { get; set; }

    public void Accept(IEmployeeVisitor visitor)
    {
        visitor.Visit(this);
    }
}

public class PartTimeEmployee : IEmployee
{
    public decimal Salary { get; set; }

    public void Accept(IEmployeeVisitor visitor)
    {
        visitor.Visit(this);
    }
}

public class Intern : IEmployee
{
    public decimal Salary { get; set; }

    public void Accept(IEmployeeVisitor visitor)
    {
        visitor.Visit(this);
    }
}

// Visitor Interface
public interface IEmployeeVisitor
{
    void Visit(FullTimeEmployee fullTimeEmployee);
    void Visit(PartTimeEmployee partTimeEmployee);
    void Visit(Intern intern);
}

// Concrete Visitor for Income Tax Calculation
public class IncomeTaxCalculator : IEmployeeVisitor
{
    public void Visit(FullTimeEmployee fullTimeEmployee)
    {
        Console.WriteLine($"Income Tax for FullTimeEmployee: ${fullTimeEmployee.Salary * 0.30m}");
    }

    public void Visit(PartTimeEmployee partTimeEmployee)
    {
        Console.WriteLine($"Income Tax for PartTimeEmployee: ${partTimeEmployee.Salary * 0.20m}");
    }

    public void Visit(Intern intern)
    {
        Console.WriteLine($"Income Tax for Intern: ${0}");  // No tax for interns
    }
}

// Concrete Visitor for Year End Bonus Calculation
public class YearEndBonusCalculator : IEmployeeVisitor
{
    public void Visit(FullTimeEmployee fullTimeEmployee)
    {
        Console.WriteLine($"Year End Bonus for FullTimeEmployee: ${fullTimeEmployee.Salary * 0.10m}");
    }

    public void Visit(PartTimeEmployee partTimeEmployee)
    {
        Console.WriteLine($"Year End Bonus for PartTimeEmployee: ${partTimeEmployee.Salary * 0.05m}");
    }

    public void Visit(Intern intern)
    {
        Console.WriteLine($"Year End Bonus for Intern: ${500}");  // Flat bonus for interns
    }
}

// Testing the Visitor Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        IEmployee[] employees = new IEmployee[] {
            new FullTimeEmployee { Salary = 60000 },
            new PartTimeEmployee { Salary = 30000 },
            new Intern { Salary = 10000 }
        };

        IEmployeeVisitor taxCalculator = new IncomeTaxCalculator();
        IEmployeeVisitor bonusCalculator = new YearEndBonusCalculator();

        Console.WriteLine("=== Income Tax Calculation ===");
        foreach (var employee in employees)
        {
            employee.Accept(taxCalculator);
        }

        Console.WriteLine("\n=== Year End Bonus Calculation ===");
        foreach (var employee in employees)
        {
            employee.Accept(bonusCalculator);
        }

        Console.ReadKey();
    }
}