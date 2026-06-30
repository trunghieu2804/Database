using System;
namespace BuilderDesignPattern
{
    //Product: Custom Meal
    public class Meal
    {
        public string Drink { get; set; }
        public string MainDish { get; set; }
        public string Side { get; set; }
        public string Dessert { get; set; }

        public void ShowMeal()
        {
            Console.WriteLine($"Drink: {Drink}");
            Console.WriteLine($"Main Dish: {MainDish}");
            Console.WriteLine($"Side: {Side}");
            Console.WriteLine($"Dessert: {Dessert}");
        }
    }

    //Builder (Abstract Builder)
    public abstract class MealBuilder
    {
        protected Meal meal = new Meal();

        public abstract void SetDrink();
        public abstract void SetMainDish();
        public abstract void SetSide();
        public abstract void SetDessert();

        public Meal GetMeal() => meal;
    }

    //Concrete Builder: Vegan Meal
    public class VeganMealBuilder : MealBuilder
    {
        public override void SetDrink()
        {
            meal.Drink = "Water";
        }

        public override void SetMainDish()
        {
            meal.MainDish = "Vegan Burger";
        }

        public override void SetSide()
        {
            meal.Side = "Salad";
        }

        public override void SetDessert()
        {
            meal.Dessert = "Fruit Bowl";
        }
    }

    //Director: Meal Creator
    public class MealCreator
    {
        public void PrepareMeal(MealBuilder builder)
        {
            builder.SetDrink();
            builder.SetMainDish();
            builder.SetSide();
            builder.SetDessert();
        }
    }
    
    //Client Code
    //Testing the Builder Design Pattern
    public class Program2
    {
        public static void Main1()
        {
            MealCreator mealCreator = new MealCreator();
            MealBuilder veganMealBuilder = new VeganMealBuilder();

            mealCreator.PrepareMeal(veganMealBuilder);
            Meal veganMeal = veganMealBuilder.GetMeal();

            Console.WriteLine("Vegan Meal:");
            veganMeal.ShowMeal();

            Console.ReadKey();
        }
    }
}