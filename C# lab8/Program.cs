using System;
Book[] books =
{
    new Book
    {
        Title = "Война и мир",
        Year  = 1869,
        IsBorrowed = false
    },
    new Book
    {
        Title = "Преступление и наказание",
        Year  = 1866,
        IsBorrowed = false
    },
    new Book
    {
        Title = "Мастер и Маргарита",
        Year  = 1967,
        IsBorrowed = false
    },
    new Book
    {
        Title = "Три мушкетёра",
        Year  = 1844,
        IsBorrowed = false
    },
    new Book
    {
        Title = "Гарри Поттер",
        Year  = 1997,
        IsBorrowed = false
    }
};


state = new LibraryState
{
    Books = books
};


// Просмотр всех книг
PrintAllBooks(state.Books);
Console.WriteLine();

// Кто-то берёт книгу
BorrowBook(state.Books, "Мастер и Маргарита");
BorrowBook(state.Books, "Три мушкетёра");
Console.WriteLine();

// Попытка взять уже взятую
BorrowBook(state.Books, "Мастер и Маргарита");
Console.WriteLine();

// Кто-то возвращает книгу
ReturnBook(state.Books, "Мастер и Маргарита");
Console.WriteLine();

// Попытка вернуть несуществующую книгу
ReturnBook(state.Books, "Несуществующая книга");
Console.WriteLine();

// Финальный список
PrintAllBooks(state.Books);


// Взять книгу по названию
static void BorrowBook(Book[] books, string title)
{
    foreach (var book in books)
    {
        if (book.Title == title)
        {
            if (book.IsBorrowed)
            {
                Console.WriteLine($"Книгу \"{title}\" уже кто-то взял.");
                return;
            }

            book.IsBorrowed = true;
            Console.WriteLine($"Книга \"{title}\" успешно выдана.");
            return;
        }
    }

    Console.WriteLine($"Книга \"{title}\" не найдена.");
}

// Вернуть книгу по названию
static void ReturnBook(Book[] books, string title)
{
    foreach (var book in books)
    {
        if (book.Title == title)
        {
            if (!book.IsBorrowed)
            {
                Console.WriteLine($"Книга \"{title}\" и так была в библиотеке (её никто не брал).");
                return;
            }

            book.IsBorrowed = false;
            Console.WriteLine($"Книга \"{title}\" успешно возвращена.");
            return;
        }
    }

    Console.WriteLine($"Нельзя вернуть книгу \"{title}\": такой книги нет.");
}

// Показать все книги
static void PrintAllBooks(Book[] books)
{
    Console.WriteLine("Список книг в библиотеке:");
    foreach (var book in books)
    {
        string status = book.IsBorrowed ? "выдана" : "в наличии";
        Console.WriteLine($"- \"{book.Title}\" ({book.Year}), статус: {status}");
    }
}


class LibraryState
{
    public Book[] Books;
}

class Book
{
    public required string Title;
    public required int Year;
    public required bool IsBorrowed; 
}
