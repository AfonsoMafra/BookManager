using BookManager.Models;
using BookManager.Repositories;

namespace BookManager.Services;

public class BookService
{
    private readonly IBookRepository _repository;

    public BookService(IBookRepository repository)
    {
        _repository = repository;
    }

    public void Add(Book book)
    {
        if (!book.IsValid())
        {
            throw new ArgumentException("The book is invalid.", nameof(book));
        }

        _repository.Add(book);
    }

    public bool Remove(Guid id) =>
        _repository.Remove(id);

    public Book? FindById(Guid id) =>
        _repository.FindById(id);

    public Book? ChangeStatus (Guid id, ReadStatus newStatus) =>
        _repository.ChangeStatus(id, newStatus);
    public IReadOnlyCollection<Book> GetAll() =>
        _repository.GetAll();
}