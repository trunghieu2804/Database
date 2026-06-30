using System;
using System.Collections.Generic;

namespace InterpreterDesignPattern3;

/// <summary>
/// a “Roman numeral interpreter” that can convert Roman numerals to their decimal counterparts. 
/// We want a system where users can input Roman numerals like “IX” or “XLII”, and the system should be able to convert these numerals into decimal numbers, i.e., 9 and 42, respectively.
/// </summary>

//Expression Interface: The primary unit of our interpreter.
public abstract class Expression
{
    public abstract string One();
    public abstract string Four();
    public abstract string Five();
    public abstract string Nine();
    public abstract int Multiplier();

    public void Interpret(Context context)
    {
        if (context.Input.Length == 0)
            return;

        if (context.Input.StartsWith(Nine()))
        {
            context.Output += 9 * Multiplier();
            context.Input = context.Input.Substring(2);
        }
        else if (context.Input.StartsWith(Four()))
        {
            context.Output += 4 * Multiplier();
            context.Input = context.Input.Substring(2);
        }
        else if (context.Input.StartsWith(Five()))
        {
            context.Output += 5 * Multiplier();
            context.Input = context.Input.Substring(1);
        }

        while (context.Input.StartsWith(One()))
        {
            context.Output += 1 * Multiplier();
            context.Input = context.Input.Substring(1);
        }
    }
}

public class Context
{
    public string Input { get; set; }
    public int Output { get; set; }
}

// Concrete Expressions: These handle specific Roman numerals
public class ThousandExpression : Expression
{
    public override string One() => "M";
    public override string Four() => " ";
    public override string Five() => " ";
    public override string Nine() => " ";
    public override int Multiplier() => 1000;
}

public class HundredExpression : Expression
{
    public override string One() => "C";
    public override string Four() => "CD";
    public override string Five() => "D";
    public override string Nine() => "CM";
    public override int Multiplier() => 100;
}

public class TenExpression : Expression
{
    public override string One() => "X";
    public override string Four() => "XL";
    public override string Five() => "L";
    public override string Nine() => "XC";
    public override int Multiplier() => 10;
}

public class OneExpression : Expression
{
    public override string One() => "I";
    public override string Four() => "IV";
    public override string Five() => "V";
    public override string Nine() => "IX";
    public override int Multiplier() => 1;
}

// Testing the Interpreter Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        string roman = "MCMXXVIII"; //1928
        Context context = new Context { Input = roman };

        // Build the 'parse tree'
        List<Expression> tree = new List<Expression>
        {
            new ThousandExpression(),
            new HundredExpression(),
            new TenExpression(),
            new OneExpression()
        };

        // Interpret
        foreach (Expression exp in tree)
        {
            exp.Interpret(context);
        }

        Console.WriteLine($"{roman} = {context.Output}");

        Console.ReadKey();
    }
}