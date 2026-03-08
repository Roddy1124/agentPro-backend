

using AutoMapper;
using MyWeddingManager.Application.Common.DTOS;
using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Mapper
{
    public class ExpenseMapper : Profile
    {
        public ExpenseMapper()
        {
            CreateMap<Expense, ExpenseDTO>();
        }
    }
}