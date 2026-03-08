using AutoMapper;
using MyWeddingManager.Application.Common.DTOS;
using MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Contracts;
using MyWeddingManager.Domain.Entities;
using MyWeddingManager.Infrastructure.Interfaces;
using System.Threading.Tasks;

namespace src.MyWeddingManager.Application.Wedding.Queries.GetWedding
{
    public class GetWeddingByIdHandler
    {
        private readonly IWeddingRepository weddingRepository;
        private readonly IMapper Mapper;
        public GetWeddingByIdHandler(IWeddingRepository weddingRepository, IMapper mapper)
        {
            this.weddingRepository = weddingRepository;
            this.Mapper = mapper;
        }

        public async Task<GetWeddingOutput> HandleAsync(int id)
        {
            var wedding = await weddingRepository.GetWeddingById(id);
            if (wedding == null)
                return null!;

            return new GetWeddingOutput
            {
                Id = wedding.Id,
                Title = wedding.Title,
                Date = wedding.Date ?? DateTime.MinValue,
                Expenses = wedding.Expenses.Select(e => new ExpenseDTO
                {
                    Title = e.Title,
                    Amount = e.Amount,
                    PaymentDueDate = e.PaymentDueDate,
                    Status = e.Status
                }).ToList(),
                TotalAmount = wedding.GetTotalAmount()
            };
        }
    }
}