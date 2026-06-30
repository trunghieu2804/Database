using System;
using System.Collections.Generic;
namespace InterpreterDesignPattern1;

/// <summary>
/// Suppose we are developing a system that evaluates permissions based on a simple rule-based language. 
/// This can be a feature in a more extensive content management system or application platform where administrators can define custom permission rules.
/// For example, an organization wants to check if an employee can access a particular resource. 
/// Rules are defined as simple expressions:
///     - role = ‘admin’
///     - department = ‘finance’ AND years_of_service > 5
///     - role = ‘manager’ OR (department = ‘HR’ AND years_of_service >= 3)
/// 
/// To implement this, we will represent each rule as an expression and evaluate them.
/// 
/// In the real world, the construction of these expressions might be driven by a user interface, configuration file, or another external source.
/// </summary>

//Expression: This is the basic unit of our interpreter.
public interface IExpression
{
    bool Interpret(Dictionary<string, dynamic> context);
}

//Terminal Expressions: These represent the terminal expressions in our rule grammar.
public class EqualsExpression : IExpression
{
    private string key;
    private dynamic value;

    public EqualsExpression(string key, dynamic value)
    {
        this.key = key;
        this.value = value;
    }

    public bool Interpret(Dictionary<string, dynamic> context)
    {
        return context.ContainsKey(key) && context[key] == value;
    }
}

public class GreaterThanExpression : IExpression
{
    private string key;
    private dynamic value;

    public GreaterThanExpression(string key, dynamic value)
    {
        this.key = key;
        this.value = value;
    }

    public bool Interpret(Dictionary<string, dynamic> context)
    {
        return context.ContainsKey(key) && context[key] > value;
    }
}

//Non-Terminal Expressions: These combine other expressions.
public class AndExpression : IExpression
{
    private IExpression expr1;
    private IExpression expr2;

    public AndExpression(IExpression expr1, IExpression expr2)
    {
        this.expr1 = expr1;
        this.expr2 = expr2;
    }

    public bool Interpret(Dictionary<string, dynamic> context)
    {
        return expr1.Interpret(context) && expr2.Interpret(context);
    }
}

public class OrExpression : IExpression
{
    private IExpression expr1;
    private IExpression expr2;

    public OrExpression(IExpression expr1, IExpression expr2)
    {
        this.expr1 = expr1;
        this.expr2 = expr2;
    }

    public bool Interpret(Dictionary<string, dynamic> context)
    {
        return expr1.Interpret(context) || expr2.Interpret(context);
    }
}

// Testing the Interpreter Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        // Rule: department = 'finance' AND years_of_service > 5
        var rule1 = new AndExpression(
            new EqualsExpression("department", "finance"),
            new GreaterThanExpression("years_of_service", 5)
        );

        // Sample employee data
        var employeeData = new Dictionary<string, dynamic>
        {
            { "role", "employee" },
            { "department", "finance" },
            { "years_of_service", 6 }
        };

        // Evaluate the rule
        bool canAccess = rule1.Interpret(employeeData);
        Console.WriteLine($"Can Access: {canAccess}");

        Console.ReadKey();
    }
}