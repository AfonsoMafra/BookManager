using BookManager.Models;

namespace BookManager.Services;

public class BookService
{
    private readonly List<Book> _books = [];

    public void Add(Book book)
    {
        _books.Add(book);
    }

    public List<Book> GetAll()
    {
        return _books;
    }
}