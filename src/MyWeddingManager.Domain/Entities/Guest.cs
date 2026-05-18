using MyWeddingManager.Domain.constants;

namespace MyWeddingManager.Domain.Entities;

public class Guest
{
    public int Id { get; private set; }
    public string Firstname { get; private set; } = string.Empty;
    public string? Lastname { get; private set; }
    public GuestStatus Status { get; private set; } = GuestStatus.Maybe;
    public int? IdTable { get; set; }
    public Table? Table { get; set; }
    public required int IdWedding { get; init; }
    public Wedding? Wedding { get; init; }

    private Guest() { } // EF Core

    public Guest(string firstname, string? lastname, int idWedding, int idTable)
    {
        Firstname = firstname;
        Lastname = lastname;
        IdWedding = idWedding;
        IdTable = idTable;

    }

    public void UpdateFirstname(string firstname)
    {
        Firstname = firstname;
    }

    public void UpdateLastname(string lastname)
    {
        Lastname = lastname;
    }

    public void UpdateStatus(GuestStatus status)
    {
        Status = status;
    }

    public void ChangeTable(int idTable)
    {
        IdTable = idTable;
    }
}

