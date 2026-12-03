using AgentPro.Domain.constants;

namespace AgentPro.Domain.Entities;

public class Player
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public int? Height { get; private set; }
    public int? Weight { get; private set; }
    public PreferredFoot PreferredFoot { get; private set; } = PreferredFoot.Right;
    public string Country { get; private set; }
    public int TransferValue { get; private set; }
    public ICollection<PlayerStats> Stats { get; private set; } = new List<PlayerStats>();
    public ICollection<PlayerContract> Contracts { get; private set; } = new List<PlayerContract>();

    private Player(string id)
    {
        Id = id;
    } // EF Core

    public Player(string firstName, string lastName, string country, int transferValue)
    {
        FirstName = firstName;
        LastName = lastName;
        Country = country;
        TransferValue = transferValue;
    }
    
    public void UpdatePlayer(string firstName, string lastName, int? height, 
        int? weight, PreferredFoot preferredFoot,  string country,int transferValue)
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