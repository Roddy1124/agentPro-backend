namespace MyWeddingManager.Application.Wedding.Contracts
{
    public record GetWeddingByIdOutputModel
    {
        public required int Id { get; init; }
        
        public required string Title { get; init; } 
        
        public required DateTime Date { get; init; }
        
        public required Decimal Budget { get; init; }
        
        public required decimal TotalAmount { get; init; }

    }
}