using MyWeddingManager.Application.Expense.Contracts;
using MyWeddingManager.Application.Guest.Contracts;
using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Contracts
{
    public class GetWeddingByIdOutputModel
    {
        public int Id { get; set; }
        
        public string Title { get; set; } = string.Empty;
        
        public DateTime Date { get; set; }
        
        public Decimal Budget { get; set; }
        
        public ICollection<ExpenseOutputModel> Expenses { get; set; } = new List<ExpenseOutputModel>();
        
        public ICollection<GuestOutputModel> Guests { get; set; } = new List<GuestOutputModel>();
        
        public decimal TotalAmount { get; set; }

    }
}