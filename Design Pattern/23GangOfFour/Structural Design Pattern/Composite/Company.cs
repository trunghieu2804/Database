namespace CompositeDesignPatternExample2;

// 1: Creating Component Interface or Abstract Class
// The Base Component Abstract class declares the common operations for both Leaf and Composite objects.
public abstract class Component
{
    //This Property is used to store the Component Name
    public string Name { get; }

    //Initializing the Name Property using Class Parameterized Constructor
    public Component(string name)
    {
        this.Name = name;
    }

    //The following GetSalary method is going to be overridden in both Leaf and Composite classes
    public abstract int GetSalary();
}

// 2: Creating Leaf Component
// This is going to be our Leaf class that represents the actual end objects. 
// A leaf Component can not have any children components.
// The Leaf object is the Object which does the actual work
public class Leaf : Component
{
    //The following Property is going to hold the salary of the Employee
    public int Salary { get; }

    //While creating the Leaf Object,
    //we need to pass the Name and the Salary of the Employee
    //The Employee Name we need to pass to the Base class constructor
    //Initializing the Salary Property using the Constructor
    public Leaf(string Name, int Salary) : base(Name)
    {
        this.Salary = Salary;
    }

    //We need to override the following GetSalary method to provide the actual implementation
    public override int GetSalary()
    {
        //We are Printing the Name and Salary of the Employee and then returning the Salary
        Console.WriteLine($"\t Name: {Name} and Salary: {Salary}");
        return Salary;
    }
}

// 3: Creating Composite Object
// This is going to be a class that represents the Composite Component. 
// A Composite Object is an Object which has Child Component. 
// The Children Component Can be a Leaf Object or Can be another Composite Object
// The Composite object delegate the actual work to their children and then combines the result.
public class Composite : Component
{
    //The Following ChildComponents variable is going to hold all the child components of a composite object
    private List<Component> ChildComponents = new List<Component>();

    //The Constructor takes the Composite Component name as the input parameter 
    //and passed that parameter value to the base class constructor
    public Composite(string name) : base(name)
    {
    }

    //The following Method is used to add Child Components inside the Composite Component
    public void AddComponent(Component NewComponent)
    {
        this.ChildComponents.Add(NewComponent);
    }

    //The following Method is used to Remove Child Components from the Composite Component
    public void RemoveComponent(Component RemoveComponent)
    {
        this.ChildComponents.Remove(RemoveComponent);
    }

    //Override the Component class GetSalary Method
    public override int GetSalary()
    {
        //int TotalSalary = 0;
        //foreach (var component in ChildComponents)
        //{
        //    var salary = component.GetSalary();
        //    TotalSalary += salary;
        //}
        //return TotalSalary;

        // Summarizing the Salary of all children
        return this.ChildComponents.Sum(x => x.GetSalary());
    }
}

// 4: Client Code
public class Program
{
    static void Main1()
    {
        // The client code works with all of the components (Both Leaf and Composite) via the base interface i.e. Component.
        // Component means the class that implements the Component abstract class
        // In our example Leaf and Composite classes implement the Component abstract class

        //Creating Leaf Objects or you can say child objects
        Component Pranaya = new Leaf("Pranaya", 22000);
        Component Rohit = new Leaf("Rohit", 33000);
        Component Anurag = new Leaf("Anurag", 42000);
        Component Priyanka = new Leaf("Priyanka", 52000);
        Component Sambit = new Leaf("Sambit", 28000);

        //Creating Composite Objects
        Composite ITDepartment = new Composite("ITDepartment");
        Composite HRDepartment = new Composite("HRDepartment");
        Composite Company = new Composite("Company");

        //Creating Tree Structure i.e. Adding Child Components inside the Composite Component
        //Adding Pranaya, Rohit, and Anurag to ITDepartment Composite Object
        ITDepartment.AddComponent(Pranaya);
        ITDepartment.AddComponent(Rohit);
        ITDepartment.AddComponent(Anurag);

        //Adding Priyanka and Sambit in HRDepartment Composite Object
        HRDepartment.AddComponent(Priyanka);
        HRDepartment.AddComponent(Sambit);

        //Adding ITDepartment and HRDepartment inside Company Composite Object
        Company.AddComponent(ITDepartment);
        Company.AddComponent(HRDepartment);

        Console.WriteLine("All Employees of the Company");
        //To Display the Price of the Computer i.e. it will display the Price of all components
        Console.WriteLine($"Total Salary of the Company: {Company.GetSalary()}");

        //To display Salaries and Employees of the IT Department
        Console.WriteLine("\nIT Department Employees");
        Console.WriteLine($"Total Salary of IT Department: {ITDepartment.GetSalary()}");

        //To display Salaries and Employees of the HR Department
        Console.WriteLine("\nHR Department Employees");
        Console.WriteLine($"Total Salary of HR Department: {HRDepartment.GetSalary()}");

        //To display Salaries and Employees of HR Department
        Console.WriteLine("\nSalary of Employee Pranaya:");
        Pranaya.GetSalary();
        Console.WriteLine($"\nSalary of Employee Anurag: ");
        Anurag.GetSalary();

        Console.Read();
    }
}