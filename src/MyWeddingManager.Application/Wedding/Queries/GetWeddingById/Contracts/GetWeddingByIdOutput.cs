
using MyWeddingManager.Application.Common.Dtos;
using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Contracts
{
    public class GetWeddingByIdOutput
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public ICollection<ExpenseDto> Expenses { get; set; } = new List<ExpenseDto>();
        public ICollection<GuestDto> Guests { get; set; } = new List<GuestDto>();
        public decimal TotalAmount { get; set; }

    }
}