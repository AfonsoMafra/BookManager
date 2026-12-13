using BookManager.Models;

namespace BookManager.Repositories;

public interface IBookRepository
{
    void Add(Book book);

    bool Remove(Guid id);

    Book? FindById(Guid id);

    Book? ChangeStatus(Guid id, ReadStatus newStatus);

    IReadOnlyCollection<Book> GetAll();
}