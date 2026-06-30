using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace ChainOfResponsibilityDesignPattern4;

/// <summary>
/// Let’s imagine a registration form in a web application where user input must be validated for various criteria:
//  - Non-Empty Check: Ensure that the fields are not left empty.
//  - Email Format Check: Ensure the email format is correct.
//  - Password Strength Check: Ensure the password is strong (e.g., at least 8 characters, contains uppercase, lowercase, and a digit).
/// </summary>


//UserInput Object
public class UserInput
{
    public string Email { get; set; }
    public string Password { get; set; }
}

//Abstract Handler
public abstract class ValidationHandler
{
    protected ValidationHandler nextHandler;

    public void SetNext(ValidationHandler handler)
    {
        nextHandler = handler;
    }

    public abstract bool Validate(UserInput input);
}

//Concrete Handlers
public class NonEmptyValidator : ValidationHandler
{
    public override bool Validate(UserInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrWhiteSpace(input.Password))
        {
            Console.WriteLine("Fields Should Not Be Empty.");
            return false;
        }
        return nextHandler?.Validate(input) ?? true;
    }
}

public class EmailFormatValidator : ValidationHandler
{
    public override bool Validate(UserInput input)
    {
        // Regex for email validation.
        bool IsValidEmail = Regex.IsMatch(input.Email, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase); 
        if (!IsValidEmail)
        {
            Console.WriteLine("Invalid Email Format.");
            return false;
        }
        return nextHandler?.Validate(input) ?? true;
    }
}

public class PasswordStrengthValidator : ValidationHandler
{
    public override bool Validate(UserInput input)
    {
        if (input.Password.Length < 8 || !input.Password.Any(char.IsUpper) ||
            !input.Password.Any(char.IsLower) || !input.Password.Any(char.IsDigit))
        {
            Console.WriteLine("Weak password. Ensure it's at least 8 characters and contains uppercase, lowercase, and a digit.");
            return false;
        }
        return nextHandler?.Validate(input) ?? true;
    }
}

//Client Code
public class Program
{
    static void Main1()
    {
        // Setup validation chain
        var nonEmptyValidator = new NonEmptyValidator();
        var emailValidator = new EmailFormatValidator();
        var passwordValidator = new PasswordStrengthValidator();

        nonEmptyValidator.SetNext(emailValidator);
        emailValidator.SetNext(passwordValidator);

        // Sample input
        var userInput = new UserInput
        {
            Email = "pranaya.rout@dotnettutorials.net",
            Password = "StrongPass123"
        };

        if (nonEmptyValidator.Validate(userInput))
        {
            Console.WriteLine("Registration Successful!");
        }
        else
        {
            Console.WriteLine("Validation Failed!");
        }

        var userInput2 = new UserInput
        {
            Email = "pranaya.rout",
            Password = "StrongPass123"
        };

        if (nonEmptyValidator.Validate(userInput2))
        {
            Console.WriteLine("Registration Successful!");
        }
        else
        {
            Console.WriteLine("Validation Failed!");
        }

        Console.ReadLine();
    }
}