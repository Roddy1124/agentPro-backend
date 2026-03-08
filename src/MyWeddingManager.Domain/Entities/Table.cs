
namespace MyWeddingManager.Domain.Entities
{
    public class Table
    {
        public int Id { get; private set; }
        public String Title { get; private set; } = string.Empty;
        public ICollection<Guest>? Guests { get; private set; }
        public required int IdWedding { get; init; }
        public Wedding? Wedding { get; init; }

        public Table() { }//EF
        public Table(int id, String title, int idWedding)
        {
            this.Id = id;
            this.Title = title;
            this.Guests = new List<Guest>();
            this.IdWedding = idWedding;

        }

        public void AddGuest(Guest guest)
        {
            Guests?.Add(guest);
        }
        public void UpdateTitle(String title)
        {
            this.Title = title;
        }
    }
}