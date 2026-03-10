
namespace MyWeddingManager.Domain.Entities
{
    public class Table
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public ICollection<Guest>? Guests { get; private set; } = new List<Guest>();
        public required int IdWedding { get; init; }
        public Wedding? Wedding { get; init; }

        public Table() { }//EF
        public Table(string title, int idWedding)
        {
            Title = title;
            IdWedding = idWedding;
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