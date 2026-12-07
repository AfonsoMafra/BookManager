using BookManager.Models;

namespace BookManager.Services;

public class BookService
{
    private readonly List<Book> _books = [];

    public void Add(Book book)
    {
        if (!book.IsValid())
        {
            throw new ArgumentException("The book is invalid.", nameof(book));
        }

        _books.Add(book);
    }

    public List<Book> GetAll()
    {
        return _books;
    }
    
    public bool Remove(Guid id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);

        if (book is null)
        {
            return false;
        }
    return _books.Remove(book);
    }

    public Book? FindById(Guid id)
    {
        return _books.FirstOrDefault(book => book.Id == id);
    }
}