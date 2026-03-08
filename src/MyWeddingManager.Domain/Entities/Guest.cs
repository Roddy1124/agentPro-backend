using System.Text.Json.Serialization;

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
    public string? Lastname { get; private set; }
    public string Status { get; private set; } = GuestStatus.Maybe;
    public int? IdTable { get; set; }
    [JsonIgnore]
    public Table? Table { get; set; }
    public required int IdWedding { get; init; }
    public Wedding? Wedding { get; init; }

    private Guest() { } // EF Core

    public Guest(int id, string firstname, string? lastname, int idWedding, int idTable)
    {
        Id = id;
        Firstname = firstname;
        Lastname = lastname;
        IdWedding = idWedding;
        IdTable = idTable;

    }

    public void UpdateFirstname(String firstname)
    {
        this.Firstname = firstname;
    }

    public void UpdateLastname(String lastname)
    {
        this.Lastname = lastname;
    }

    public void UpdateStatus(String status)
    {
        this.Status = status;
    }

    public void ChangeTable(int idTable)
    {
        this.IdTable = idTable;
    }
}

