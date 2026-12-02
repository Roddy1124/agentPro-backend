namespace AgentPro.Domain.Entities;

public class Agent
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public string Surname { get; private set; }

    private Agent()
    {
        Id = Guid.NewGuid().ToString();
    } // EF Core

    public Agent(string name, string surname)
    {
        Name = name;
        Surname = surname;

    }
}