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
            var book = new Book();
            Console.Write("Enter the book title: ");
            book.Title = Console.ReadLine() ?? string.Empty;
            Console.Write("Enter the book author: ");
            book.Author = Console.ReadLine() ?? string.Empty;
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