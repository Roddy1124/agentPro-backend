namespace AgentPro.Domain.Entities;

public class Agent : BaseEntity
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string Name { get; private set; }
    public string Surname { get; private set; }

    private Agent(string id)
    {
        Id = id;
    } // EF Core

    public Agent(string name, string surname)
    {
        Name = name;
        Surname = surname;

    }
}