using BookManager.Models;
using BookManager.Repositories;
using BookManager.Services;

IBookRepository repository = new InMemoryBookRepository();
var bookService = new BookService(repository);

while (true)
{
    Console.Clear();

    Console.WriteLine("=== Book Manager ===");
    Console.WriteLine("1 - Add Book");
    Console.WriteLine("2 - List Books");
    Console.WriteLine("3 - Remove Book");
    Console.WriteLine("4 - Find Book by ID");
    Console.WriteLine("5 - Change Book Status");
    Console.WriteLine("6 - Exit");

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
                Console.WriteLine(
                    "The title, author and publication year must be valid.");
                break;
            }

            bookService.Add(book);
            Console.WriteLine("Book added successfully.");
            break;

        case "2":
            Console.WriteLine("List Books selected");

            Console.WriteLine("Which books would you like to list?");
            Console.WriteLine("1 - All books");
            Console.WriteLine("2 - Want to Read");
            Console.WriteLine("3 - Currently Reading");
            Console.WriteLine("4 - Read");
            Console.WriteLine("5 - Abandoned");

            var listOption = Console.ReadLine();

            IEnumerable<Book> booksToDisplay = listOption switch
            {
                "1" => bookService.GetAll(),
                "2" => bookService.GetAll().Where(b => b.Status == ReadStatus.WantToRead),
                "3" => bookService.GetAll().Where(b => b.Status == ReadStatus.CurrentlyReading),
                "4" => bookService.GetAll().Where(b => b.Status == ReadStatus.Read),
                "5" => bookService.GetAll().Where(b => b.Status == ReadStatus.Abandoned),
                _ => Enumerable.Empty<Book>()
            };

            if (listOption is not ("1" or "2" or "3" or "4" or "5"))
            {
                Console.WriteLine("Invalid option. Please choose a number from 1 to 5.");
                break;
            }
            
            var bookList = booksToDisplay.ToList();
            if (bookList.Count == 0)
            {
                Console.WriteLine($"Empty list for the selected status.");
            }
            else
            {
                foreach (var b in bookList)
                {
                    Console.WriteLine(
                    $"- [{b.Id}] {"[" + b.Status + "]"} {b.Title} by {b.Author} ({b.PublicationYear})");
                }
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

            if (foundBook is null)
            {
                Console.WriteLine("Book not found.");
            }
            else
            {
                Console.WriteLine(
                    $"Book found: {foundBook.Title} by {foundBook.Author} " +
                    $"({foundBook.PublicationYear})");
            }

            break;

        case "5" :
            Console.WriteLine("Change Book Status selected");
            Console.Write("Enter the book ID to change status: ");

            var bookIdInput = Console.ReadLine();

            if (!Guid.TryParse(bookIdInput, out var bookIdInputGuid))
            {
                Console.WriteLine("Please enter a valid book ID.");
                break;
            }

            var foundBookById = bookService.FindById(bookIdInputGuid);

            if (foundBookById is null)
            {
                Console.WriteLine("Book not found.");
                break;
            }

            Console.WriteLine("Enter the  Status of the book to change: ");
            foreach (var status in Enum.GetValues<ReadStatus>())
            {
                Console.WriteLine($"{(int)status} - {status}");
            }
            var newStatusInput = Console.ReadLine();

            if (!int.TryParse(newStatusInput, out var newStatusInt) ||
                !Enum.IsDefined(typeof(ReadStatus), newStatusInt))
            {
                Console.WriteLine("Please enter a valid status number.");
                break;
            }

            var newStatus = (ReadStatus)newStatusInt;
            bookService.ChangeStatus(foundBookById.Id, newStatus);
            Console.WriteLine($"Book status changed to {newStatus}.");
            break;
        case "6":
            Console.WriteLine("Exiting...");
            return;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}