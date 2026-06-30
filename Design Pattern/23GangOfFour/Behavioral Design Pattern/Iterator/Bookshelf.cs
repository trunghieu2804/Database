using System;
using System.Collections.Generic;

namespace IteratorDesignPattern2;

/// <summary>
/// Imagine you have a bookshelf, and you want to provide a way for readers to browse books on the shelf without knowing how the books are organized.
/// </summary>

//Define the Book
public class Book
{
    public string Title { get; private set; }
    public string Author { get; private set; }

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }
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

//Implement a concrete aggregate, Bookshelf, and its iterator
public class Bookshelf : IAggregate<Book>
{
    private List<Book> _books = new List<Book>();

    public void Add(Book book)
    {
        _books.Add(book);
    }

    public IIterator<Book> CreateIterator()
    {
        return new BookshelfIterator(this);
    }

    private class BookshelfIterator : IIterator<Book>
    {
        private Bookshelf _bookshelf;
        private int _currentIndex = 0;

        public BookshelfIterator(Bookshelf bookshelf)
        {
            _bookshelf = bookshelf;
        }

        public bool HasNext()
        {
            return _currentIndex < _bookshelf._books.Count;
        }

        public Book Next()
        {
            return _bookshelf._books[_currentIndex++];
        }
    }
}

//Client Code
public class Program
{
    static void Main1()
    {
        var shelf = new Bookshelf();
        shelf.Add(new Book("C#.NET", "Pranaya Rout"));
        shelf.Add(new Book("ASP.NET Core", "Prateek Sahoo"));
        shelf.Add(new Book("Entity Framework", "Hina Sharma"));

        var iterator = shelf.CreateIterator();
        while (iterator.HasNext())
        {
            var book = iterator.Next();
            Console.WriteLine($"Title: {book.Title}, Author: {book.Author}");
        }

        Console.ReadKey();
    }
}