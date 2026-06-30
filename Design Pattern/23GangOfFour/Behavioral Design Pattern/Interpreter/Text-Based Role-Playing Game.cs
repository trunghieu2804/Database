using System;
namespace InterpreterDesignPattern6;

/// <summary>
/// let’s explore the problem of a text-based role-playing game (RPG) where players give commands in sentences to control their character. 
/// In our text-based RPG, players can issue commands like:
///     - move north 10 steps
///     - attack dragon with sword
///     - pick gold
/// 
/// We aim to interpret these sentences and convert them into actions in the game.
/// 
/// In a real-world RPG, you’d likely have more complex commands, richer context, and more sophisticated parsing logic. 
/// The Interpreter Design Pattern would help keep your parsing logic structured and maintainable.
/// </summary>

//Context Class:
//This class will encapsulate the current state or context of the interpretation.
public class Context
{
    public string Action { get; set; }
    public string Target { get; set; }
    public string ToolOrDirection { get; set; }
    public int Quantity { get; set; }
    // ... any other context-specific properties.
}

//Expression Interface:
//This will define our basic contract for interpreting player commands.
public interface IExpression
{
    void Interpret(Context context);
}

//Concrete Expressions
public class MoveExpression : IExpression
{
    public void Interpret(Context context)
    {
        Console.WriteLine($"Character is moving {context.ToolOrDirection} by {context.Quantity} steps.");
    }
}

public class AttackExpression : IExpression
{
    public void Interpret(Context context)
    {
        Console.WriteLine($"Character is attacking {context.Target} using {context.ToolOrDirection}.");
    }
}

public class PickExpression : IExpression
{
    public void Interpret(Context context)
    {
        Console.WriteLine($"Character is picking up {context.Target}.");
    }
}

//Parser
public class CommandInterpreter
{
    public IExpression Parse(string command, Context context)
    {
        var words = command.Split(' ');

        if (command.StartsWith("move"))
        {
            context.Action = "move";
            context.ToolOrDirection = words[1];
            context.Quantity = Convert.ToInt32(words[2]);

            return new MoveExpression();
        }
        else if (command.StartsWith("attack"))
        {
            context.Action = "attack";
            context.Target = words[1];
            context.ToolOrDirection = words[3];

            return new AttackExpression();
        }
        else if (command.StartsWith("pick"))
        {
            context.Action = "pick";
            context.Target = words[1];

            return new PickExpression();
        }

        throw new ArgumentException("Invalid command");
    }
}

// Testing the Interpreter Design Pattern
// Client Code
public class Client
{
    public static void Main1()
    {
        var commands = new[]
        {
            "move north 10 steps",
            "attack dragon with sword",
            "pick gold"
        };

        var interpreter = new CommandInterpreter();

        foreach (var command in commands)
        {
            var context = new Context();
            var expression = interpreter.Parse(command, context);

            expression.Interpret(context);
        }

        Console.ReadKey();
    }
}