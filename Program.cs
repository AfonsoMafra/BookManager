using BookManager.Models;
using BookManager.Services;

var bookService = new BookService();

while (true)
{
    Console.Clear();

    Console.WriteLine("=== Book Manager ===");
    Console.WriteLine("1 - Add Book");
    Console.WriteLine("2 - List Books");
    Console.WriteLine("3 - Exit");

    Console.Write("\nChoose an option: ");

    var option = Console.ReadLine();

    switch (option)
    {
        case "1":
            Console.WriteLine("Add Book selected");
            Console.Write("Enter the book title: ");
            var title = Console.ReadLine() ?? string.Empty;
            Console.Write("Enter the book author: ");
            var author = Console.ReadLine() ?? string.Empty;
            Console.Write("Enter the book publication year: ");
            var yearInput = Console.ReadLine();

            if (!int.TryParse(yearInput, out var year))
            {
                Console.WriteLine("Please enter a valid publication year.");
                break;
            }

            var book = new Book
            {
                Title = title,
                Author = author,
                PublicationYear = year
            };

            if (!book.IsValid())
            {
                Console.WriteLine("The title, author and publication year must be valid.");
                break;
            }

            bookService.Add(book);
            break;

        case "2":
            Console.WriteLine("List Books selected");
            foreach (var b in bookService.GetAll())
            {
                Console.WriteLine($"- {b.Title} by {b.Author}");
            }
            break;

        case "3":
            return;

        default:
            Console.WriteLine("Invalid option");
            break;
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}