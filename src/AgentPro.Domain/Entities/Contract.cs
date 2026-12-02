namespace AgentPro.Domain.Entities;

public class Contract
{
    public string Id { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public string PlayerId { get; init; }
    public Player Player { get; private set; }

    private Contract()
    {
        Id = Guid.NewGuid().ToString();
    }
    public Contract(DateTime startDate, DateTime endDate, string playerId)
    {
        StartDate = startDate;
        EndDate = endDate;
        PlayerId = playerId;
    }
}