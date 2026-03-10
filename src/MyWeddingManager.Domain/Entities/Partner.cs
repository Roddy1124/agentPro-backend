namespace MyWeddingManager.Domain.Entities
{
    public class Partner
    {
        public int Id { get; private set; }
        public string Firstname { get; private set; } = string.Empty;
        public string? Lastname { get; private set; }
        public string Role { get; private set; } = string.Empty;
        public int IdWedding { get; private set; }
        public Wedding? Wedding { get; private set; }

        private Partner() { } // EF Core

        public Partner(string firstname, string? lastname, string role)
        {
            Firstname = firstname;
            Lastname = lastname;
            Role = role;
        }

        public void UpdateFirstname(string firstname)
        {
            Firstname = firstname;
        }

        public void UpdateLastname(string lastname)
        {
            Lastname = lastname;
        }

    }
}