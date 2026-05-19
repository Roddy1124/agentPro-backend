namespace myWeddingManager_backend.Wedding.Contracts;

public record WeddingInputModel
{
    public required string Title { get; init; } 
        
    public required DateTime Date { get; init; }
        
    public Decimal? Budget { get; init; }
}