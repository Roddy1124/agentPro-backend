using AgentPro.Domain.Enums;

namespace AgentPro.Domain.Entities;

public class Player : BaseEntity
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string? FirstName { get; private set; }
    public string LastName { get; private set; }
    public string? Height { get; private set; }
    public string? Weight { get; private set; }
    public PreferredFoot? PreferredFoot { get; private set; }
    public string Nationality { get; private set; }
    public DateOnly? BirthDate { get; private set; }
    public int? TransferValue { get; private set; }
    public PlayerPosition? Position { get; private set; }
    public string? ClubId { get; private set; }
    public Club? Club { get; private set; }
    public int? ExternalId { get; private set; }
    public ICollection<PlayerStats> Stats { get; private set; } = new List<PlayerStats>();
    public ICollection<PlayerContract> Contracts { get; private set; } = new List<PlayerContract>();

    private Player(string id)
    {
        Id = id;
    } // EF Core

    public Player(){}

    public Player(string firstName, string lastName,
        string? height, string? weight, PreferredFoot? preferredFoot, 
        string nationality, DateOnly? birthDate ,int? transferValue, PlayerPosition? position, string? clubId, int? externalId)
    {
        Id = Guid.NewGuid().ToString();
        FirstName = firstName;
        LastName = lastName;
        Height = height;
        Weight = weight;
        PreferredFoot = preferredFoot;
        Nationality = nationality;
        BirthDate = birthDate;
        TransferValue = transferValue;
        Position = position;
        ClubId = clubId;
        ExternalId = externalId;
    }
    
    public void UpdatePlayer(Player player)
    {
      FirstName = player.FirstName;
      LastName = player.LastName;
      Height = player.Height;
      Weight = player.Weight;
      PreferredFoot = player.PreferredFoot;
      Nationality = player.Nationality;
      TransferValue = player.TransferValue;
      Position =  player.Position;
      BirthDate = player.BirthDate;
    }

    public void TransferPlayer(string clubId)
    {
        ClubId = clubId;
    }
}