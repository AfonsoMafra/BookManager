using Xunit;
using BookManager.Models;
using BookManager.Services;

namespace BookManager.Tests;

public class BookServiceTests
{
    [Fact]
    public void Add_WithValidBook_ShouldStoreBook()
    {
        var service = new BookService();
        var book = CreateValidBook();

        service.Add(book);

        Assert.Contains(book, service.GetAll());
    }

    [Fact]
    public void Add_WithInvalidBook_ShouldThrowException()
    {
        var service = new BookService();
        var book = new Book
        {
            Title = "",
            Author = "Author",
            PublicationYear = 2026
        };

        Assert.Throws<ArgumentException>(() => service.Add(book));
    }

    [Fact]
    public void Remove_WithExistingId_ShouldRemoveBook()
    {
        var service = new BookService();
        var book = CreateValidBook();
        service.Add(book);

        var removed = service.Remove(book.Id);

        Assert.True(removed);
        Assert.DoesNotContain(book, service.GetAll());
    }

    [Fact]
    public void Remove_WithUnknownId_ShouldReturnFalse()
    {
        var service = new BookService();

        var removed = service.Remove(Guid.NewGuid());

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
        var service = new BookService();
        var book = CreateValidBook();
        service.Add(book);

        var foundBook = service.FindById(book.Id);

        Assert.NotNull(foundBook);
        Assert.Same(book, foundBook);
    }

    [Fact]
    public void FindById_WithUnknownId_ShouldReturnNull()
    {
        var service = new BookService();

        var foundBook = service.FindById(Guid.NewGuid());

        Assert.Null(foundBook);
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