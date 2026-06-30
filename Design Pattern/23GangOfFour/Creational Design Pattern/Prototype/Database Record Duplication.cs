using System;
namespace PrototypeDesignPattern
{
    /// <summary>
    /// Suppose you’re working on an HR application where employees have profiles. 
    /// Occasionally, temporary or contract staff are brought in, and their details are similar to existing employees (maybe they’re from the same agency or have similar roles). 
    /// Instead of manually inputting all the details again, HR wants to duplicate an existing profile and modify the necessary fields.
    /// </summary>
    //Prototype - IEmployeePrototype Interface
    public interface IEmployeePrototype
    {
        IEmployeePrototype Clone();
    }

    //Concrete Prototype - EmployeeProfile Class
    public class EmployeeProfile : IEmployeePrototype
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Role { get; set; }
        public decimal Salary { get; set; }

        public IEmployeePrototype Clone()
        {
            return new EmployeeProfile
            {
                Name = this.Name,
                Address = this.Address,
                Role = this.Role,
                Salary = this.Salary
            };
        }

        public void DisplayProfile()
        {
            Console.WriteLine($"Name: {Name} | Address: {Address} | Role: {Role} | Salary: ${Salary}");
        }
    }
    
    //Client Code
    //Testing the Prototype Design Pattern
    public class Program7
    {
        public static void Main1()
        {
            // Existing employee profile in the HR database
            EmployeeProfile existingEmployee = new EmployeeProfile
            {
                Name = "John Doe",
                Address = "123 Main St, Cityville",
                Role = "Software Developer",
                Salary = 75000
            };

            Console.WriteLine("Existing Employee Profile:");
            existingEmployee.DisplayProfile();

            // HR wants to create a profile for a new temporary staff member with a similar role and salary
            EmployeeProfile tempEmployee = (EmployeeProfile)existingEmployee.Clone();
            tempEmployee.Name = "Jane Smith";
            tempEmployee.Address = "456 Elm St, Cityville";

            Console.WriteLine("\nNew Temporary Employee Profile:");
            tempEmployee.DisplayProfile();

            Console.ReadKey();
        }
    }
}