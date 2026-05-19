using MyWeddingManager.Domain.constants;

namespace MyWeddingManager.Domain.Entities
{
    public class Partner
    {
        public string Id { get; private set; }
        public string Firstname { get; private set; } = string.Empty;
        public string? Lastname { get; private set; }
        public PartnerRole Role { get; private set; }
        public string WeddingId { get; private set; }
        public Wedding? Wedding { get; private set; }

        private Partner()
        {
            Id = Guid.NewGuid().ToString();
        } // EF Core

        public Partner(string firstname, string? lastname, PartnerRole role)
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