using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Domain;

public class Wedding
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public DateTime? Date { get; private set; }
    public ICollection<Guest>? Guests { get; private set; }

    public int nale;
    private Wedding() { } // EF Core

    public Wedding(int id, string title, DateTime date)
    {
        Id = id;
        Title = title;
        Date = date;
        Guests = new List<Guest>();
    }
}
