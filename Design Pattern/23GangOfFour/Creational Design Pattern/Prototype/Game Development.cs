using System;
namespace PrototypeDesignPattern
{
    /// <summary>
    /// The Prototype design pattern is frequently used in game development to instantiate multiple instances of game entities without incurring the overhead of constructing each one from scratch.
    ///   - Scenario: Consider a game where players can collect and deploy creatures into battles. 
    ///               Each creature has a base type, but they might have variations like random bonuses or color tweaks when deployed in battle. 
    ///               Instead of recreating every creature from scratch, the game uses the Prototype pattern to clone a base creature and apply any variations quickly.
    ///   - Objective: Efficiently generate battle-ready creatures by cloning a prototype and adjusting properties if needed.
    /// </summary>
    //Prototype - ICreaturePrototype Interface
    public interface ICreaturePrototype
    {
        ICreaturePrototype Clone();
    }

    //Concrete Prototype - Creature Class
    public class Creature : ICreaturePrototype
    {
        public string Type { get; set; }
        public int BaseHealth { get; set; }
        public int BaseAttack { get; set; }
        public string Color { get; set; }

        public ICreaturePrototype Clone()
        {
            return new Creature
            {
                Type = this.Type,
                BaseHealth = this.BaseHealth,
                BaseAttack = this.BaseAttack,
                Color = this.Color
            };
        }

        public void DisplayStats()
        {
            Console.WriteLine($"{Type} | Health: {BaseHealth} | Attack: {BaseAttack} | Color: {Color}");
        }
    }
    
    //Client Code
    //Testing the Prototype Design Pattern
    public class Program8
    {
        public static void Main1()
        {
            // Base creature prototype loaded from the game database
            Creature dragonPrototype = new Creature
            {
                Type = "Dragon",
                BaseHealth = 100,
                BaseAttack = 50,
                Color = "Red"
            };

            Console.WriteLine("Dragon Prototype:");
            dragonPrototype.DisplayStats();

            // Player deploys a dragon in battle, but there's a 10% health bonus in this battle
            Creature battleDragon = (Creature)dragonPrototype.Clone();
            battleDragon.BaseHealth = (int)(battleDragon.BaseHealth * 1.1); // 10% bonus

            Console.WriteLine("\nBattle Dragon with Health Bonus:");
            battleDragon.DisplayStats();

            Console.ReadKey();
        }
    }
}