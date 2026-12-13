using Xunit;
using BookManager.Models;
using BookManager.Services;
using BookManager.Repositories;

namespace BookManager.Tests;

public class BookServiceTests
{
    [Fact]
    public void Add_WithValidBook_ShouldStoreBook()
    {
        IBookRepository repository = new InMemoryBookRepository();
        var bookService = new BookService(repository);
        var book = CreateValidBook();

        bookService.Add(book);

        Assert.Contains(book, bookService.GetAll());
    }

    [Fact]
    public void GetAll_WithMultipleBooks_ShouldReturnAllBooks()
    {
        IBookRepository repository = new InMemoryBookRepository();
        var bookService = new BookService(repository);
        var book1 = CreateValidBook();
        var book2 = CreateValidBook();
        bookService.Add(book1);
        bookService.Add(book2);

        var allBooks = bookService.GetAll();

        Assert.Contains(book1, allBooks);
        Assert.Contains(book2, allBooks);
        Assert.Equal(2, allBooks.Count);
    }

    [Fact]
    public void Add_WithInvalidBook_ShouldThrowException()
    {
        IBookRepository repository = new InMemoryBookRepository();
        var bookService = new BookService(repository);
        var book = new Book
        {
            Title = "",
            Author = "Author",
            PublicationYear = 2026
        };

        Assert.Throws<ArgumentException>(() => bookService.Add(book));
    }

    [Fact]
    public void Remove_WithExistingId_ShouldRemoveBook()
    {
        IBookRepository repository = new InMemoryBookRepository();
        var bookService = new BookService(repository);
        var book = CreateValidBook();
        bookService.Add(book);

        var removed = bookService.Remove(book.Id);

        Assert.True(removed);
        Assert.DoesNotContain(book, bookService.GetAll());
    }

    [Fact]
    public void Remove_WithUnknownId_ShouldReturnFalse()
    {
        IBookRepository repository = new InMemoryBookRepository();
        var bookService = new BookService(repository);

        var removed = bookService.Remove(Guid.NewGuid());

        Assert.False(removed);
    }

    [Theory]
    [InlineData("", "Author", 2026)]
    [InlineData("Title", "", 2026)]
    [InlineData("Title", "Author", 0)]
    public void IsValid_WithInvalidProperties_ShouldReturnFalse(
        string title,
        string author,
        int publicationYear)
    {
        var book = new Book
        {
            Title = title,
            Author = author,
            PublicationYear = publicationYear
        };

        Assert.False(book.IsValid());
    }

    [Fact]
    public void FindById_WithExistingBook_ShouldReturnBook()
    {
        IBookRepository repository = new InMemoryBookRepository();
        var bookService = new BookService(repository);
        var book = CreateValidBook();
        bookService.Add(book);

        var foundBook = bookService.FindById(book.Id);

        Assert.NotNull(foundBook);
        Assert.Same(book, foundBook);
    }

    [Fact]
    public void FindById_WithUnknownId_ShouldReturnNull()
    {
        IBookRepository repository = new InMemoryBookRepository();
        var bookService = new BookService(repository);

        var foundBook = bookService.FindById(Guid.NewGuid());

        Assert.Null(foundBook);
    }

    [Fact]
    public void ReadStatus_WithDefaultStatus_ShouldBeWantToRead()
    {
        IBookRepository repository = new InMemoryBookRepository();
        var bookService = new BookService(repository);
        var book = CreateValidBook();

        bookService.Add(book);

        var bookFoundByID = bookService.FindById(book.Id);

        Assert.NotNull(bookFoundByID);

        var currentBookStatus = bookFoundByID.Status;
        var expectedStatus = ReadStatus.WantToRead;

        Assert.Equal(expectedStatus, currentBookStatus);
    }

    [Theory]
    [InlineData(ReadStatus.WantToRead)]
    [InlineData(ReadStatus.CurrentlyReading)]
    [InlineData(ReadStatus.Read)]
    [InlineData(ReadStatus.Abandoned)]
    public void ReadStatus_ChangeStatusToNewStatus_ShouldUpdateStatus(ReadStatus newStatus)
    {
        IBookRepository repository = new InMemoryBookRepository();
        var bookService = new BookService(repository);
        var book = CreateValidBook();

        bookService.Add(book);
        var bookFoundByID = bookService.FindById(book.Id);
        Assert.NotNull(bookFoundByID);

        bookService.ChangeStatus(book.Id, newStatus);

        Assert.Equal(newStatus, bookFoundByID.Status);
    }


    private static Book CreateValidBook()
    {
        return new Book
        {
            Title = "Clean Code",
            Author = "Robert C. Martin",
            PublicationYear = 2008
        };
    }
}