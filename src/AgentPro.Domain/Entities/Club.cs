namespace AgentPro.Domain.Entities;

public class Club : BaseEntity
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string Name { get; private set; }
    public string? Address { get; set; }
    public string? City { get; private set; }
    public string? StadiumName { get; private set; }
    public string Country { get; private set; }
    public int? ExternalId { get; private set; }
    
    public ICollection<Player> Players { get; private set; } = new List<Player>();
    
    private Club(string id)
    {
        Id = id;
    } // EF Core

    public Club(){}
    public Club(string name, string country, int? externalId)
    {
        Id = Guid.NewGuid().ToString();
        Name = name;
        Country = country;
        ExternalId = externalId;
    }

    public void UpdateClub(Club club)
    {
        Name = club.Name;
        Country = club.Country;
    }
}