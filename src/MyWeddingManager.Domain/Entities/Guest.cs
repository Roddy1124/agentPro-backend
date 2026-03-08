namespace MyWeddingManager.Domain.Entities;

public static class GuestStatus
{
    public const string Present = "present";
    public const string NotPresent = "not_present";
    public const string Maybe = "maybe";
}


public class Guest
{
    public int Id { get; private set; }
    public string Firstname { get; private set; } = string.Empty;
    public string? Lastname { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;

    // Foreign key
    public int IdWedding { get; private set; }

    // Navigation property
    public Wedding? Wedding { get; private set; }

    private Guest() { } // EF Core

    public Guest(int id, string firstname, string? lastname, int idWedding)
    {
        Id = id;
        Firstname = firstname;
        Lastname = lastname;
        Status = GuestStatus.Maybe;
        IdWedding = idWedding;
    }
}
