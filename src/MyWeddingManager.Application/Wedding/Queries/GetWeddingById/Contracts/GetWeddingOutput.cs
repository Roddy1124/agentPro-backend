
using MyWeddingManager.Application.Common.DtoS;
using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Contracts
{
    public class GetWeddingOutput
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public ICollection<ExpenseDto> Expenses { get; set; } = new List<ExpenseDto>();
        public decimal TotalAmount { get; set; }

    }
}