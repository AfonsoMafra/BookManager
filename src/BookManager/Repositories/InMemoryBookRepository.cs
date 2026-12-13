using BookManager.Models;

namespace BookManager.Repositories;

public class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _books = [];

    public void Add(Book book) => _books.Add(book);

    public bool Remove(Guid id)
    {
        var book = FindById(id);
        return book is not null && _books.Remove(book);
    }

    public Book? FindById(Guid id) =>
        _books.FirstOrDefault(book => book.Id == id);

    public Book? ChangeStatus(Guid id, ReadStatus newStatus)
    {
        var book = FindById(id);
        if (book is not null)
        {
            book.Status = newStatus;
        }
        return book;
    }

    public IReadOnlyCollection<Book> GetAll() =>
        _books.AsReadOnly();
}