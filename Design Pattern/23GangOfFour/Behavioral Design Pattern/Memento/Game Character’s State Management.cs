using System;
using System.Collections.Generic;

namespace MementoDesignPattern4;

/// <summary>
/// allow players to save and load the character’s state. A character has health, attack, and defense attributes in a game. 
/// The player can save the character’s state before attempting a challenging level. 
/// If the character is defeated, the player can restore the saved state instead of accepting the weaker state.
/// </summary>

//CharacterMemento - Represents the memento storing the character's attributes.
public class CharacterMemento
{
    public int Health { get; }
    public int Attack { get; }
    public int Defense { get; }

    public CharacterMemento(int health, int attack, int defense)
    {
        Health = health;
        Attack = attack;
        Defense = defense;
    }
}

//GameCharacter - Represents the game character. 
//It can create a memento and restore its attributes from a memento.
public class GameCharacter
{
    public int Health { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }

    public GameCharacter(int health, int attack, int defense)
    {
        Health = health;
        Attack = attack;
        Defense = defense;
    }

    public CharacterMemento SaveState()
    {
        return new CharacterMemento(Health, Attack, Defense);
    }

    public void RestoreState(CharacterMemento memento)
    {
        Health = memento.Health;
        Attack = memento.Attack;
        Defense = memento.Defense;
    }
}

//CharacterStateCaretaker - Manages the saved character states.
public class CharacterStateCaretaker
{
    private Stack<CharacterMemento> _states = new Stack<CharacterMemento>();

    public void SaveCharacterState(CharacterMemento memento)
    {
        _states.Push(memento);
    }

    public CharacterMemento GetLastSavedState()
    {
        return _states.Pop();
    }
}

// Testing the Memento Design Pattern
// Client Code
public class Client
{   
    public static void Main1()
    {
        GameCharacter hero = new GameCharacter(100, 50, 30);  // Health, Attack, Defense
        CharacterStateCaretaker caretaker = new CharacterStateCaretaker();

        Console.WriteLine($"Initial State: Health={hero.Health}, Attack={hero.Attack}, Defense={hero.Defense}");

        // Player decides to save the current state before facing a boss.
        caretaker.SaveCharacterState(hero.SaveState());

        // The character is defeated by the boss and loses health and attack power.
        hero.Health -= 50;
        hero.Attack -= 20;

        Console.WriteLine($"After Boss Fight: Health={hero.Health}, Attack={hero.Attack}, Defense={hero.Defense}");

        // Player decides to restore the saved state.
        hero.RestoreState(caretaker.GetLastSavedState());

        Console.WriteLine($"Restored State: Health={hero.Health}, Attack={hero.Attack}, Defense={hero.Defense}");

        Console.ReadKey();
    }
}