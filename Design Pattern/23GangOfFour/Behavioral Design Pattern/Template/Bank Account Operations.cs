using System;
namespace TemplateMethodDesignPattern8;

/// <summary>
/// Let’s consider the domain of financial transactions, focusing on bank account operations. 
/// While performing operations on a bank account, most of the operations follow a standard set of steps. 
/// For example, in withdrawing and depositing funds, it’s necessary to log in, validate the account, perform the operation, and log the transaction. 
/// However, the specifics of the “perform operation” step would differ based on whether it’s a withdrawal or deposit.
/// </summary>

//Abstract Class(Template)
public abstract class BankOperation
{
    // Template method
    public void ExecuteOperation()
    {
        Login();
        ValidateAccount();
        PerformOperation();
        LogTransaction();
    }

    private void Login()
    {
        Console.WriteLine("Logging into the bank system...");
    }

    private void ValidateAccount()
    {
        Console.WriteLine("Validating account credentials...");
    }

    protected abstract void PerformOperation();

    private void LogTransaction()
    {
        Console.WriteLine("Logging the transaction details...");
    }
}

//Concrete Implementations:
//For Withdrawal
public class WithdrawFunds : BankOperation
{
    private double amount;

    public WithdrawFunds(double amount)
    {
        this.amount = amount;
    }

    protected override void PerformOperation()
    {
        Console.WriteLine($"Withdrawing ${amount} from the account...");
    }
}

//For Deposit
public class DepositFunds : BankOperation
{
    private double amount;

    public DepositFunds(double amount)
    {
        this.amount = amount;
    }

    protected override void PerformOperation()
    {
        Console.WriteLine($"Depositing ${amount} to the account...");
    }
}

// Testing the Template Method Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        Console.WriteLine("Executing Withdrawal Operation:");
        BankOperation withdrawal = new WithdrawFunds(100);
        withdrawal.ExecuteOperation();

        Console.WriteLine("\nExecuting Deposit Operation:");
        BankOperation deposit = new DepositFunds(150);
        deposit.ExecuteOperation();

        Console.ReadKey();
    }
}