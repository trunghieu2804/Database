using System.Collections.Generic;
using System;
namespace FluentInterfaceDesignPattern
{
    public class Pizza
    {
        public string Size { get; set; }
        public string Crust { get; set; }
        public List<string> Toppings { get; private set; } = new List<string>();

        public override string ToString()
        {
            return $"{Size} inch {Crust} crust pizza with {string.Join(", ", Toppings)}";
        }
    }

    //Wrapper Class
    public class PizzaBuilder
    {
        private Pizza _pizza = new Pizza();

        public PizzaBuilder WithSize(string size)
        {
            _pizza.Size = size;
            return this;
        }

        public PizzaBuilder WithCrust(string crust)
        {
            _pizza.Crust = crust;
            return this;
        }

        public PizzaBuilder AddTopping(string topping)
        {
            _pizza.Toppings.Add(topping);
            return this;
        }

        public Pizza Build()
        {
            return _pizza;
        }
    }

    // Testing the Fluent Interface Design Pattern
    public class Program7
    {
        public static void Main1()
        {
            PizzaBuilder builder = new PizzaBuilder();
            Pizza myPizza = builder.WithSize("12")
                                   .WithCrust("thin")
                                   .AddTopping("Mushrooms")
                                   .AddTopping("Pepperoni")
                                   .Build();

            Console.WriteLine(myPizza.ToString());
            Console.ReadKey();
        }
    }
}