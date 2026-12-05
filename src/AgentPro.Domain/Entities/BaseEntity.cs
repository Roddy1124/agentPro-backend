namespace AgentPro.Domain.Entities;

public abstract class BaseEntity
{
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
    public bool IsDeleted { get; private set; }
    
    
    public void SetCreatedAt()
    {
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void SetUpdatedAt()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
    }

    public void Restore()
    {
        IsDeleted = false;
    }
}