using AutoMapper;
using MyWeddingManager.Application.Expense.Contracts;

namespace MyWeddingManager.Application.Expense.Mappers
{
    public class ExpenseMapper : Profile
    {
        public ExpenseMapper()
        {
            CreateMap<Domain.Entities.Expense, ExpenseOutputModel>();
        }
    }
}