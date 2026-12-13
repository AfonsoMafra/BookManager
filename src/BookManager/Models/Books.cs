namespace BookManager.Models;

public class Book
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Title { get; set; } = string.Empty;

    public required string Author { get; set; } = string.Empty;

    public int PublicationYear { get; set; } = 1;

    public ReadStatus Status { get; set; } = ReadStatus.WantToRead;


    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(Title)
            && !string.IsNullOrWhiteSpace(Author)
            && PublicationYear > 0;
    }
}

public enum ReadStatus
{
    WantToRead,
    CurrentlyReading,
    Read,
    Abandoned
}