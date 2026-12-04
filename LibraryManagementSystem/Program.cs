using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem;

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public string ISBN { get; }
    public bool IsBorrowed { get; private set; }

    public Book(string title, string author, string isbn)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        IsBorrowed = false;
    }

    public bool Borrow()
    {
        if (IsBorrowed) return false;
        IsBorrowed = true;
        return true;
    }

    public void Return() => IsBorrowed = false;

    public override string ToString() =>
        $"Title: {Title} | Author: {Author} | ISBN: {ISBN} | Status: {(IsBorrowed ? "Borrowed" : "Available")}";
}

public class LibraryCard
{
    public string CardNumber { get; }

    public LibraryCard(string cardNumber) => CardNumber = cardNumber;
}

public class LibraryMember
{
    public string Name { get; }
    public int MemberId { get; }
    public LibraryCard Card { get; }
    public List<BorrowedBook> BorrowedBooks { get; } = new();

    public LibraryMember(string name, int memberId, LibraryCard card)
    {
        Name = name;
        MemberId = memberId;
        Card = card;
    }
}

public class BorrowedBook
{
    public Book Book { get; }
    public DateTime BorrowDate { get; }
    public DateTime DueDate { get; }

    public BorrowedBook(Book book, DateTime borrowDate, DateTime dueDate)
    {
        Book = book;
        BorrowDate = borrowDate;
        DueDate = dueDate;
    }
}

public class Library
{
    private readonly List<Book> books = new();
    private readonly List<LibraryMember> members = new();
    private int nextMemberId = 1;
    private int nextCardNumber = 1001;

    public void AddBook(string title, string author, string isbn)
    {
        if (books.Any(b => b.ISBN.Equals(isbn, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("A book with this ISBN already exists.");
            return;
        }

        books.Add(new Book(title, author, isbn));
        Console.WriteLine("Book added successfully.");
    }

    public void RemoveBook(string isbn)
    {
        Book? book = FindBook(isbn);
        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if (book.IsBorrowed)
        {
            Console.WriteLine("Cannot remove a borrowed book. It must be returned first.");
            return;
        }

        books.Remove(book);
        Console.WriteLine("Book removed successfully.");
    }

    public void DisplayBooks(bool availableOnly = false)
    {
        var list = availableOnly ? books.Where(b => !b.IsBorrowed).ToList() : books;

        if (list.Count == 0)
        {
            Console.WriteLine("No books to display.");
            return;
        }

        foreach (Book book in list)
            Console.WriteLine(book);
    }

    public void RegisterMember(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Member name cannot be empty.");
            return;
        }

        var card = new LibraryCard($"LIB-{nextCardNumber++}");
        var member = new LibraryMember(name.Trim(), nextMemberId++, card);
        members.Add(member);

        Console.WriteLine($"Member registered successfully. Member ID: {member.MemberId}, Library Card: {card.CardNumber}");
    }

    public void DisplayMembers()
    {
        if (members.Count == 0)
        {
            Console.WriteLine("No registered members.");
            return;
        }

        foreach (var member in members)
            Console.WriteLine($"ID: {member.MemberId} | Name: {member.Name} | Card: {member.Card.CardNumber}");
    }

    public void BorrowBook(string cardNumber, string isbn)
    {
        LibraryMember? member = FindMemberByCard(cardNumber);
        if (member == null)
        {
            Console.WriteLine("Invalid library card.");
            return;
        }

        Book? book = FindBook(isbn);
        if (book == null)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if (!book.Borrow())
        {
            Console.WriteLine("This book is currently unavailable.");
            return;
        }

        DateTime borrowDate = DateTime.Today;
        DateTime dueDate = borrowDate.AddDays(14);
        member.BorrowedBooks.Add(new BorrowedBook(book, borrowDate, dueDate));

        Console.WriteLine($"Book borrowed successfully. Due date: {dueDate:yyyy-MM-dd}");
    }

    public void ReturnBook(string cardNumber, string isbn)
    {
        LibraryMember? member = FindMemberByCard(cardNumber);
        if (member == null)
        {
            Console.WriteLine("Invalid library card.");
            return;
        }

        BorrowedBook? borrowed = member.BorrowedBooks
            .FirstOrDefault(x => x.Book.ISBN.Equals(isbn, StringComparison.OrdinalIgnoreCase));

        if (borrowed == null)
        {
            Console.WriteLine("This member has not borrowed this book.");
            return;
        }

        borrowed.Book.Return();
        member.BorrowedBooks.Remove(borrowed);
        Console.WriteLine("Book returned successfully.");
        if (DateTime.Today > borrowed.DueDate)
            Console.WriteLine($"Notice: This book was returned {(DateTime.Today - borrowed.DueDate).Days} day(s) late.");
    }

    public void DisplayMemberBorrowedBooks(string cardNumber)
    {
        LibraryMember? member = FindMemberByCard(cardNumber);
        if (member == null)
        {
            Console.WriteLine("Invalid library card.");
            return;
        }

        Console.WriteLine($"Borrowed books for {member.Name}:");
        if (member.BorrowedBooks.Count == 0)
        {
            Console.WriteLine("No books currently borrowed.");
            return;
        }

        foreach (var item in member.BorrowedBooks)
            Console.WriteLine($"{item.Book.Title} | Borrowed: {item.BorrowDate:yyyy-MM-dd} | Due: {item.DueDate:yyyy-MM-dd}");
    }

    private Book? FindBook(string isbn) =>
        books.FirstOrDefault(b => b.ISBN.Equals(isbn, StringComparison.OrdinalIgnoreCase));

    private LibraryMember? FindMemberByCard(string cardNumber) =>
        members.FirstOrDefault(m => m.Card.CardNumber.Equals(cardNumber, StringComparison.OrdinalIgnoreCase));
}

public static class Program
{
    public static void Main()
    {
        Library library = new();

        // Sample data to make the system easy to test.
        library.AddBook("Clean Code", "Robert C. Martin", "9780132350884");
        library.AddBook("The Pragmatic Programmer", "Andrew Hunt", "9780201616224");

        while (true)
        {
            Console.WriteLine("\n========== LIBRARY MANAGEMENT SYSTEM ==========");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Remove Book");
            Console.WriteLine("3. Display All Books");
            Console.WriteLine("4. Display Available Books");
            Console.WriteLine("5. Register Member");
            Console.WriteLine("6. Display Members");
            Console.WriteLine("7. Borrow Book");
            Console.WriteLine("8. Return Book");
            Console.WriteLine("9. Display Member's Borrowed Books");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Book title: ");
                    string title = Console.ReadLine() ?? "";
                    Console.Write("Author: ");
                    string author = Console.ReadLine() ?? "";
                    Console.Write("ISBN: ");
                    string isbn = Console.ReadLine() ?? "";
                    if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(isbn))
                        Console.WriteLine("All book fields are required.");
                    else
                        library.AddBook(title, author, isbn);
                    break;

                case "2":
                    Console.Write("ISBN: ");
                    library.RemoveBook(Console.ReadLine() ?? "");
                    break;

                case "3":
                    library.DisplayBooks();
                    break;

                case "4":
                    library.DisplayBooks(availableOnly: true);
                    break;

                case "5":
                    Console.Write("Member name: ");
                    library.RegisterMember(Console.ReadLine() ?? "");
                    break;

                case "6":
                    library.DisplayMembers();
                    break;

                case "7":
                    Console.Write("Library card number: ");
                    string borrowCard = Console.ReadLine() ?? "";
                    Console.Write("Book ISBN: ");
                    string borrowIsbn = Console.ReadLine() ?? "";
                    library.BorrowBook(borrowCard, borrowIsbn);
                    break;

                case "8":
                    Console.Write("Library card number: ");
                    string returnCard = Console.ReadLine() ?? "";
                    Console.Write("Book ISBN: ");
                    string returnIsbn = Console.ReadLine() ?? "";
                    library.ReturnBook(returnCard, returnIsbn);
                    break;

                case "9":
                    Console.Write("Library card number: ");
                    library.DisplayMemberBorrowedBooks(Console.ReadLine() ?? "");
                    break;

                case "0":
                    Console.WriteLine("Thank you for using the Library Management System!");
                    return;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }
}
