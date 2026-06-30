using System;
namespace TemplateMethodDesignPattern5;

/// <summary>
/// Consider an application where users can view step-by-step instructions for cooking various dishes. 
/// While all recipes will have the steps of “Preparation”, “Cooking”, and “Serving”, the specifics of each step may differ based on the dish.
/// </summary>

//Abstract Class(Template)
public abstract class Recipe
{
    // The template method
    public void MakeDish()
    {
        Preparation();
        Cooking();
        Serving();
    }

    protected abstract void Preparation();
    protected abstract void Cooking();
    protected abstract void Serving();
}

//Concrete Implementations:
//For Pasta
public class PastaRecipe : Recipe
{
    protected override void Preparation()
    {
        Console.WriteLine("Boiling water, selecting pasta type, and preparing ingredients.");
    }

    protected override void Cooking()
    {
        Console.WriteLine("Cooking pasta in boiling water, preparing sauce on the side.");
    }

    protected override void Serving()
    {
        Console.WriteLine("Serving pasta with sauce and optional cheese on top.");
    }
}

//For Grilled Chicken
public class GrilledChickenRecipe : Recipe
{
    protected override void Preparation()
    {
        Console.WriteLine("Marinating the chicken with herbs and spices.");
    }

    protected override void Cooking()
    {
        Console.WriteLine("Grilling the chicken until well-cooked.");
    }

    protected override void Serving()
    {
        Console.WriteLine("Serving grilled chicken with side vegetables.");
    }
}

// Testing the Template Method Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        Console.WriteLine("Making Pasta:");
        Recipe pasta = new PastaRecipe();
        pasta.MakeDish();

        Console.WriteLine("\nMaking Grilled Chicken:");
        Recipe grilledChicken = new GrilledChickenRecipe();
        grilledChicken.MakeDish();

        Console.ReadKey();
    }
}