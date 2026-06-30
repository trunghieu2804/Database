using System;
namespace LoggingProxyDesignPattern2;

/// <summary>
/// an e-banking application, whenever a user initiates a funds transfer, we want to log this operation for audit purposes. 
/// But, at the same time, we don’t want the core transfer logic combined with the logging logic.
/// </summary>


//Subject Interface(Banking Operations):
//This interface will define the operations that our bank supports.
public interface IBankingOperation
{
    void TransferFunds(string fromAccount, string toAccount, decimal amount);
}

//Real Subject(Actual Banking Operations):
//This class will implement the IBankingOperation interface and perform the actual fund transfer.
public class BankingService : IBankingOperation
{
    public void TransferFunds(string fromAccount, string toAccount, decimal amount)
    {
        // Logic to transfer funds.
        Console.WriteLine($"Transferred {amount:C} from {fromAccount} to {toAccount}.");
    }
}

//Logging Proxy:
//This is our proxy that will intercept calls to TransferFunds and log them.
public class LoggingBankingProxy : IBankingOperation
{
    private readonly IBankingOperation _bankingService;
    private readonly ILogger _logger;

    public LoggingBankingProxy(IBankingOperation bankingService, ILogger logger)
    {
        _bankingService = bankingService;
        _logger = logger;
    }

    public void TransferFunds(string fromAccount, string toAccount, decimal amount)
    {
        _logger.Log($"Initiating transfer of {amount:C} from {fromAccount} to {toAccount}.");
        _bankingService.TransferFunds(fromAccount, toAccount, amount);
        _logger.Log($"Transfer of {amount:C} from {fromAccount} to {toAccount} completed.");
    }
}

//Logger Interface & Console Logger Implementation:
//This remains unchanged from the previous example.
public interface ILogger
{
    void Log(string message);
}

public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"LOG: {message}");
    }
}

//Client Code
//Testing Logging Proxy Design Pattern
public class Program
{
    public static void Main1()
    {
        IBankingOperation bankingService = new BankingService();
        ILogger logger = new ConsoleLogger();
        IBankingOperation proxyBankingService = new LoggingBankingProxy(bankingService, logger);

        proxyBankingService.TransferFunds("AccountA", "AccountB", 1000m);
        Console.ReadKey();
    }
}