
using MyWeddingManager.Application.Common.DTOS;
using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Contracts
{
    public class GetWeddingOutput
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public ICollection<ExpenseDTO> Expenses { get; set; } = new List<ExpenseDTO>();
        public decimal TotalAmount { get; set; }

    }
}