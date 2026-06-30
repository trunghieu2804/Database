using System;
using System.Collections.Generic;

namespace IteratorDesignPattern7;

/// <summary>
/// Suppose a restaurant offers different types of menus: Breakfast, Lunch, and Dinner. 
/// Each menu has a list of items. 
/// A waiter should be able to print out every item from all the menus sequentially without managing each menu separately.
/// </summary>

//Define the MenuItem
public class MenuItem
{
    public string Name { get; set; }
    public double Price { get; set; }
}

//Define the Iterator and Aggregate interfaces
public interface IIterator<T>
{
    bool HasNext();
    T Next();
}

public interface IAggregate<T>
{
    IIterator<T> CreateIterator();
}

//Implement the Menus
public class Menu : IAggregate<MenuItem>
{
    private List<MenuItem> _items = new List<MenuItem>();

    public void AddItem(MenuItem item)
    {
        _items.Add(item);
    }

    public IIterator<MenuItem> CreateIterator()
    {
        return new MenuIterator(this);
    }

    private class MenuIterator : IIterator<MenuItem>
    {
        private Menu _menu;
        private int _currentIndex = 0;

        public MenuIterator(Menu menu)
        {
            _menu = menu;
        }

        public bool HasNext()
        {
            return _currentIndex < _menu._items.Count;
        }

        public MenuItem Next()
        {
            return _menu._items[_currentIndex++];
        }
    }
}

//Client Code
public class Program
{
    static void Main1()
    {
        var breakfastMenu = new Menu();
        breakfastMenu.AddItem(new MenuItem { Name = "Idli", Price = 5.99 });
        breakfastMenu.AddItem(new MenuItem { Name = "Dosa", Price = 6.99 });

        var lunchMenu = new Menu();
        lunchMenu.AddItem(new MenuItem { Name = "Burger", Price = 17.49 });
        lunchMenu.AddItem(new MenuItem { Name = "Salad", Price = 14.99 });

        var menus = new List<Menu> { breakfastMenu, lunchMenu };

        foreach (var menu in menus)
        {
            var iterator = menu.CreateIterator();
            while (iterator.HasNext())
            {
                var item = iterator.Next();
                Console.WriteLine($"Item: {item.Name}, Price: ${item.Price}");
            }
        }
        
        Console.ReadLine();
    }
}