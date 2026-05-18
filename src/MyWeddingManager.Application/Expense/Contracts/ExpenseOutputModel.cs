
namespace MyWeddingManager.Application.Expense.Contracts
{
    public record ExpenseOutputModel
    {
        public required int Id { get; init; }
        public required string Title { get; init; }
        public required decimal Amount { get; init; }
        public DateTime? PaymentDueDate { get; init; }
        public required string Status { get; init; }
        public int? IdPartner { get; init; }
    }
}