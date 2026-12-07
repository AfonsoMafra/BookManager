using BookManager.Models;
using BookManager.Services;

var bookService = new BookService();

while (true)
{
    Console.Clear();

    Console.WriteLine("=== Book Manager ===");
    Console.WriteLine("1 - Add Book");
    Console.WriteLine("2 - List Books");
    Console.WriteLine("3 - Remove Book");
    Console.WriteLine("4 - Find Book by ID");
    Console.WriteLine("5 - Exit");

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
                Console.WriteLine($"- [{b.Id}] {b.Title} by {b.Author} ({b.PublicationYear})");
            }
            break;

        case "3":
            Console.WriteLine("Remove Book selected");
            Console.Write("Enter the book ID to remove: ");
            var idInput = Console.ReadLine();

            if (!Guid.TryParse(idInput, out var id))
            {
                Console.WriteLine("Please enter a valid book ID.");
                break;
            }

            if (!bookService.Remove(id))
            {
                Console.WriteLine("Book not found.");
            }
            else
            {
                Console.WriteLine("Book removed successfully.");
            }
            break;

        case "4":
            Console.WriteLine("Find Book by ID selected");
            Console.Write("Enter the book ID to find: ");
            var findIdInput = Console.ReadLine();

            if (!Guid.TryParse(findIdInput, out var findId))
            {
                Console.WriteLine("Please enter a valid book ID.");
                break;
            }

            var foundBook = bookService.FindById(findId);

            if (foundBook == null)
            {
                Console.WriteLine("Book not found.");
            }
            else
            {
                Console.WriteLine($"Book found: {foundBook.Title} by {foundBook.Author} ({foundBook.PublicationYear})");
            }
            break;

        case "5":
            Console.WriteLine("Exiting...");
            return;
        default:
            Console.WriteLine("Invalid option");
        break;
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}