using System;
using System.Collections.Generic;
using System.Linq;

// Represents a library that stores books
public class Library
{
    // Name of the library
    public string Name { get; set; }

    // List storing all books
    private List<Book> Books { get; set; }

    // Constructor initializes library name and book list
    public Library(string name)
    {
        Name = name;
        Books = new List<Book>();
    }

    // Adds a book to the library
    public void AddBook(Book book)
    {
        Books.Add(book);
        Console.WriteLine($"Added: {book}");
    }

    // Removes a book using ISBN
    public bool RemoveBook(string isbn)
    {
        Book bookToRemove = Books.FirstOrDefault(b => b.ISBN == isbn);

        if (bookToRemove != null)
        {
            Books.Remove(bookToRemove);
            Console.WriteLine($"Removed: {bookToRemove}");
            return true;
        }

        Console.WriteLine("Book not found.");
        return false;
    }

    // Displays all available books
    public void DisplayAvailableBooks()
    {
        Console.WriteLine("Available Books:");

        foreach (var book in Books)
        {
            Console.WriteLine(book);
        }
    }

    // Finds and returns a book using ISBN
    public Book GetBook(string isbn)
    {
        return Books.FirstOrDefault(b => b.ISBN == isbn);
    }
}