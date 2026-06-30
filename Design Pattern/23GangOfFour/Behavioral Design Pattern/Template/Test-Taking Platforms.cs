using System;
namespace TemplateMethodDesignPattern4;

/// <summary>
/// Imagine an online test platform where tests have common steps but might differ in how questions are presented or evaluated based on the type of test, e.g., multiple-choice test, true/false test, or short-answer test.
///     - Start the Test.
///     - Display Questions.
///     - Collect Responses.
///     - Evaluate Responses.
///     - Display Results.
/// </summary>

//Abstract Class(Template)
public abstract class OnlineTest
{
    // The template method
    public void ConductTest()
    {
        StartTest();
        DisplayQuestions();
        CollectResponses();
        EvaluateResponses();
        DisplayResults();
    }

    private void StartTest()
    {
        Console.WriteLine("Starting the test...");
    }

    protected abstract void DisplayQuestions();
    protected abstract void CollectResponses();
    protected abstract void EvaluateResponses();

    private void DisplayResults()
    {
        Console.WriteLine("Displaying test results...");
    }
}

//Concrete Implementations:
//For Multiple Choice Test
public class MultipleChoiceTest : OnlineTest
{
    protected override void DisplayQuestions()
    {
        Console.WriteLine("Displaying multiple-choice questions.");
    }

    protected override void CollectResponses()
    {
        Console.WriteLine("Collecting choices for multiple-choice questions.");
    }

    protected override void EvaluateResponses()
    {
        Console.WriteLine("Evaluating choices for multiple-choice questions.");
    }
}

//For True/False Test
public class TrueFalseTest : OnlineTest
{
    protected override void DisplayQuestions()
    {
        Console.WriteLine("Displaying true/false questions.");
    }

    protected override void CollectResponses()
    {
        Console.WriteLine("Collecting responses for true/false questions.");
    }

    protected override void EvaluateResponses()
    {
        Console.WriteLine("Evaluating responses for true/false questions.");
    }
}

// Testing the Template Method Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        Console.WriteLine("Conducting Multiple Choice Test:");
        OnlineTest multipleChoiceTest = new MultipleChoiceTest();
        multipleChoiceTest.ConductTest();

        Console.WriteLine("\nConducting True/False Test:");
        OnlineTest trueFalseTest = new TrueFalseTest();
        trueFalseTest.ConductTest();

        Console.ReadKey();
    }
}