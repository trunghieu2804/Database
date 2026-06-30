using System;
namespace InterpreterDesignPattern2;

/// <summary>
/// A calculator application that allows users to input mathematical expressions, such as “3 + 5 – 2” or “4 * 2 / 2”, and get results. 
/// The application should be able to interpret these expressions and produce the correct output.
/// 
/// In real-world situations, the parser would need to handle more complex scenarios, possibly with parentheses or order of operations.
/// </summary>

//Expression Interface: The primary unit of our interpreter.
public interface IExpression
{
    double Interpret();
}

//Terminal Expressions: These handle the basic units of our language, namely numbers.
public class NumberExpression : IExpression
{
    private double number;

    public NumberExpression(double number)
    {
        this.number = number;
    }

    public double Interpret()
    {
        return number;
    }
}

//Non-Terminal Expressions: These handle operations involving other expressions.
public class AddExpression : IExpression
{
    private IExpression leftExpression;
    private IExpression rightExpression;

    public AddExpression(IExpression left, IExpression right)
    {
        leftExpression = left;
        rightExpression = right;
    }

    public double Interpret()
    {
        return leftExpression.Interpret() + rightExpression.Interpret();
    }
}

public class SubtractExpression : IExpression
{
    // Similar to AddExpression, but subtraction is done
    private IExpression leftExpression;
    private IExpression rightExpression;

    public SubtractExpression(IExpression left, IExpression right)
    {
        leftExpression = left;
        rightExpression = right;
    }

    public double Interpret()
    {
        return leftExpression.Interpret() - rightExpression.Interpret();
    }
}

public class MultiplyExpression : IExpression
{
    // Similar structure, performing multiplication
    private IExpression leftExpression;
    private IExpression rightExpression;

    public MultiplyExpression(IExpression left, IExpression right)
    {
        leftExpression = left;
        rightExpression = right;
    }

    public double Interpret()
    {
        return leftExpression.Interpret() * rightExpression.Interpret();
    }
}

public class DivideExpression : IExpression
{
    // Similar structure, performing division and checking if the denominator is not zero
    // Similar structure, performing multiplication
    private IExpression leftExpression;
    private IExpression rightExpression;

    public DivideExpression(IExpression left, IExpression right)
    {
        leftExpression = left;
        rightExpression = right;
    }

    public double Interpret()
    {
        return leftExpression.Interpret() / rightExpression.Interpret();
    }
}

//Parser: We will create a simple parser to construct our expressions based on the input.
public class Parser
{
    public IExpression Parse(string expression)
    {
        // This is a rudimentary parser for the sake of the example. In a real-world scenario, this would be more robust.

        var tokens = expression.Split(' ');

        IExpression leftExpression = new NumberExpression(double.Parse(tokens[0]));

        for (int i = 1; i < tokens.Length; i += 2)
        {
            switch (tokens[i])
            {
                case "+":
                    leftExpression = new AddExpression(leftExpression, new NumberExpression(double.Parse(tokens[i + 1])));
                    break;
                case "-":
                    leftExpression = new SubtractExpression(leftExpression, new NumberExpression(double.Parse(tokens[i + 1])));
                    break;
                case "*":
                    leftExpression = new MultiplyExpression(leftExpression, new NumberExpression(double.Parse(tokens[i + 1])));
                    break;
                case "/":
                    leftExpression = new DivideExpression(leftExpression, new NumberExpression(double.Parse(tokens[i + 1])));
                    break;
            }
        }

        return leftExpression;
    }
}

// Testing the Interpreter Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        var parser = new Parser();
        var expression = parser.Parse("3 + 5 - 2");

        Console.WriteLine($"Result: {expression.Interpret()}");

        Console.ReadKey();
    }
}