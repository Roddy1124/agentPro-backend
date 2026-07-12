
namespace MyWeddingManager.Domain.Entities
{
    public class Table
    {
        public string Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public ICollection<Guest>? Guests { get; private set; } = new List<Guest>();
        public required string WeddingId { get; init; }
        public Wedding? Wedding { get; init; }

        public Table()
        { 
            Id = Guid.NewGuid().ToString();
        }//EF
        public Table(string title, string weddingId)
        {
            Title = title;
            WeddingId = weddingId;
        }

        public void AddGuest(Guest guest)
        {
            Guests?.Add(guest);
        }
        public void UpdateTitle(string title)
        {
            Title = title;
        }
    }
}