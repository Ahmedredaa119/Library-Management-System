# Library Management System (C#)

A console-based Library Management System built with C# and .NET 8 to practice Object-Oriented Programming.

## Features
- Register library members and generate unique library card numbers.
- Add, remove, and display books.
- Display available books only.
- Borrow and return books using a library card and ISBN.
- Track each member's borrowed books, borrow dates, and 14-day due dates.
- Validate invalid cards, missing books, duplicate ISBNs, unavailable books, and invalid returns.
- Prevent removing a book while it is borrowed.

## OOP concepts
- **Encapsulation:** book availability is changed through `Borrow()` and `Return()` methods.
- **Classes and objects:** `Book`, `LibraryMember`, `LibraryCard`, `BorrowedBook`, and `Library`.
- **Composition:** a member owns a library card and a list of borrowed-book records.
- **Abstraction of operations:** the `Library` class manages the system's business rules.

## Run
Install the .NET 8 SDK, open a terminal in this folder, then run:

```bash
dotnet run
```

Two sample books are added automatically when the program starts.

## First-time test
1. Choose `5` to register a member and note the generated card number (for example, `LIB-1001`).
2. Choose `3` to see all books and copy an ISBN.
3. Choose `7` to borrow a book using the card number and ISBN.
4. Choose `9` to see the member's borrowed books and due date.
5. Choose `4` to confirm the borrowed book is no longer available.
6. Choose `8` to return it.
