using MyWeddingManager.Domain.constants;

namespace MyWeddingManager.Domain.Entities;

public class Guest
{
    public string Id { get; private set; }
    public string Firstname { get; private set; } = string.Empty;
    public string? Lastname { get; private set; }
    public GuestStatus Status { get; private set; } = GuestStatus.Maybe;
    public string? TableId { get; set; }
    public Table? Table { get; set; }
    public required string WeddingId { get; init; }
    public Wedding? Wedding { get; init; }

    private Guest()
    {
        Id = Guid.NewGuid().ToString();
    } // EF Core

    public Guest(string firstname, string? lastname, string weddingId, string tableId)
    {
        Firstname = firstname;
        Lastname = lastname;
        WeddingId = weddingId;
        TableId = tableId;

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

    public void ChangeTable(string tableId)
    {
        TableId = tableId;
    }
}

