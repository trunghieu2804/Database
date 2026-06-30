using System;
using System.Collections.Generic;

namespace FlyweightDesignPattern1
{
    /// <summary>
    /// Imagine we have a forest with thousands of trees, and each tree has attributes like species, age, health status, and so on. 
    /// However, a tree’s graphics representation (color, texture) mainly depends on its species and not the individual tree.
    /// 
    /// In this scenario, the tree’s graphical representation (texture, color, etc.) can be the shared state (intrinsic), while the tree’s position, age, and health can be unique for each tree (extrinsic).
    /// </summary>

    // The Flyweight class
    class TreeType
    {
        public string Name { get; }
        public string Color { get; }
        public string Texture { get; }

        public TreeType(string name, string color, string texture)
        {
            Name = name;
            Color = color;
            Texture = texture;
        }

        public void Draw(int x, int y)
        {
            Console.WriteLine($"Drawn a {Name} tree with {Color} color and {Texture} texture at ({x}, {y})");
        }
    }

    // The Flyweight Factory
    class TreeFactory
    {
        private static readonly Dictionary<string, TreeType> _treeTypes = new Dictionary<string, TreeType>();

        public static TreeType GetTreeType(string name, string color, string texture)
        {
            var key = $"{name}_{color}_{texture}";
            if (!_treeTypes.ContainsKey(key))
            {
                var type = new TreeType(name, color, texture);
                _treeTypes.Add(key, type);
            }

            return _treeTypes[key];
        }
    }

    // The context class that uses the Flyweight
    class Tree
    {
        private readonly TreeType _treeType;
        private readonly int _x;
        private readonly int _y;

        public Tree(int x, int y, TreeType treeType)
        {
            _x = x;
            _y = y;
            _treeType = treeType;
        }

        public void Draw()
        {
            _treeType.Draw(_x, _y);
        }
    }
    
    //Simulation (Client Usage)
    //Testing the Flyweight Design Pattern 
    public class Program
    {
        public static void Main1()
        {
            var forest = new List<Tree>();

            // Adding trees to forest
            forest.Add(new Tree(1, 2, TreeFactory.GetTreeType("Pine", "Green", "PineTexture")));
            forest.Add(new Tree(10, 20, TreeFactory.GetTreeType("Pine", "Green", "PineTexture")));
            forest.Add(new Tree(5, 7, TreeFactory.GetTreeType("Oak", "Brown", "OakTexture")));

            foreach (var tree in forest)
            {
                tree.Draw();
            }

            Console.ReadKey();
        }
    }
}