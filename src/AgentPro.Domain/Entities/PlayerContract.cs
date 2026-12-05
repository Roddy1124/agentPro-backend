namespace AgentPro.Domain.Entities;

public class PlayerContract : BaseEntity
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public string PlayerId { get; private set; }
    public Player Player { get; private set; }

    private PlayerContract(string id)
    {
        Id = id;
    }
    public PlayerContract(DateTime startDate, DateTime endDate, string playerId)
    {
        StartDate = startDate;
        EndDate = endDate;
        PlayerId = playerId;
    }
}