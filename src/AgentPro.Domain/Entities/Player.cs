using AgentPro.Domain.Enums;

namespace AgentPro.Domain.Entities;

public class Player
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string? Height { get; private set; }
    public string? Weight { get; private set; }
    public PreferredFoot? PreferredFoot { get; private set; }
    public string Country { get; private set; }
    public int? TransferValue { get; private set; }
    
    public int? ExternalId { get; private set; }
    public ICollection<PlayerStats> Stats { get; private set; } = new List<PlayerStats>();
    public ICollection<PlayerContract> Contracts { get; private set; } = new List<PlayerContract>();

    private Player(string id)
    {
        Id = id;
    } // EF Core

    public Player(string firstName, string lastName,
        string? height, string? weight, PreferredFoot? preferredFoot, string country, int? transferValue, int? externalId)
    {
        FirstName = firstName;
        LastName = lastName;
        Height = height;
        Weight = weight;
        PreferredFoot = preferredFoot;
        Country = country;
        TransferValue = transferValue;
        ExternalId = externalId;
    }

    

    public void UpdatePlayer(string firstName, string lastName, string? height, 
        string? weight, PreferredFoot? preferredFoot,  string country,int transferValue)
    {
      FirstName = firstName;
      LastName = lastName;
      Height = height;
      Weight = weight;
      PreferredFoot = preferredFoot;
      Country = country;
      TransferValue = transferValue;
    }
}