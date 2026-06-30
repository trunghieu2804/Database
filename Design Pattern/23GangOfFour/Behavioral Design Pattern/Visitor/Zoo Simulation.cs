using System;
namespace VisitorDesignPattern4;

/// <summary>
/// Let’s consider a zoo simulation where different animals behave differently when a person visits them. 
/// In this case, the animals can be our “Elements,” and different types of people (like a Veterinarians, a Caretaker, or a Visitor) can be our “Visitors”.
/// 
/// This design makes it very easy to introduce a new role/person (like a Trainer) without modifying the existing animal classes. Likewise, if the zoo adds a new animal, only the visitors need to be updated, providing a clear separation of concerns.
/// </summary>

// Element Interface
interface IAnimal
{
    void Accept(IVisitor visitor);
}

// Concrete Elements
class Lion : IAnimal
{
    public void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}

class Dolphin : IAnimal
{
    public void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}

class Bird : IAnimal
{
    public void Accept(IVisitor visitor)
    {
        visitor.Visit(this);
    }
}

// Visitor Interface
interface IVisitor
{
    void Visit(Lion lion);
    void Visit(Dolphin dolphin);
    void Visit(Bird bird);
}

// Concrete Visitors
class Veterinarian : IVisitor
{
    public void Visit(Lion lion)
    {
        Console.WriteLine("Examines the lion's health.");
    }

    public void Visit(Dolphin dolphin)
    {
        Console.WriteLine("Checks the dolphin's breathing.");
    }

    public void Visit(Bird bird)
    {
        Console.WriteLine("Inspects the bird's wings.");
    }
}

class Caretaker : IVisitor
{
    public void Visit(Lion lion)
    {
        Console.WriteLine("Feeds the lion some meat.");
    }

    public void Visit(Dolphin dolphin)
    {
        Console.WriteLine("Feeds the dolphin some fish.");
    }

    public void Visit(Bird bird)
    {
        Console.WriteLine("Gives seeds to the bird.");
    }
}

class ZooVisitor : IVisitor
{
    public void Visit(Lion lion)
    {
        Console.WriteLine("Watches the lion from a distance.");
    }

    public void Visit(Dolphin dolphin)
    {
        Console.WriteLine("Observes the dolphin playing.");
    }

    public void Visit(Bird bird)
    {
        Console.WriteLine("Listens to the bird's song.");
    }
}

// Testing the Visitor Design Pattern
// Client Code
public class Program
{
    public static void Main1()
    {
        IAnimal lion = new Lion();
        IAnimal dolphin = new Dolphin();
        IAnimal bird = new Bird();

        IVisitor vet = new Veterinarian();
        IVisitor caretaker = new Caretaker();
        IVisitor visitor = new ZooVisitor();

        Console.WriteLine("Veterinarian visits:");
        lion.Accept(vet);
        dolphin.Accept(vet);
        bird.Accept(vet);

        Console.WriteLine("\nCaretaker visits:");
        lion.Accept(caretaker);
        dolphin.Accept(caretaker);
        bird.Accept(caretaker);

        Console.WriteLine("\nZoo visitor visits:");
        lion.Accept(visitor);
        dolphin.Accept(visitor);
        bird.Accept(visitor);

        Console.ReadKey();
    }
}