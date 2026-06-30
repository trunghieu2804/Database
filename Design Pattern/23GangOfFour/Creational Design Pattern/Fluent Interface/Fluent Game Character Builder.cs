using System.Collections.Generic;
namespace FluentInterfaceDesignPattern
{
    // Core Classes
    public class GameCharacter
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public string Weapon { get; set; }
        public List<string> Skills { get; private set; } = new List<string>();
    }

    // Fluent Character Builder
    public class CharacterBuilder
    {
        private readonly GameCharacter _character = new GameCharacter();

        public CharacterBuilder Named(string name)
        {
            _character.Name = name;
            return this;
        }

        public CharacterBuilder WithHealth(int health)
        {
            _character.Health = health;
            return this;
        }

        public CharacterBuilder Wielding(string weapon)
        {
            _character.Weapon = weapon;
            return this;
        }

        public CharacterBuilder WithSkill(string skill)
        {
            _character.Skills.Add(skill);
            return this;
        }

        public GameCharacter Build()
        {
            return _character;
        }
    }

    //Testing the Fluent Interface Design Pattern
    public class Program2
    {
        public static void Main1()
        {
            var hero = new CharacterBuilder()
            .Named("Aragorn")
            .WithHealth(100)
            .Wielding("Sword")
            .WithSkill("Leadership")
            .WithSkill("Swordsmanship")
            .Build();

            Console.WriteLine($"Name: {hero.Name}");
            Console.WriteLine($"Weapon: {hero.Weapon}");
            Console.WriteLine($"Skills: {string.Join(", ", hero.Skills)}");
            // Outputs:
            // Name: Aragorn
            // Weapon: Sword
            // Skills: Leadership, Swordsmanship

            Console.ReadKey();
        }
    }
}