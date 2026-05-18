using AutoMapper;
using MyWeddingManager.Application.Wedding.Contracts;

namespace MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Mappers
{
    public class GetWeddingByIdMapper : Profile
    {
        public GetWeddingByIdMapper()
        {
            CreateMap<Domain.Entities.Wedding, GetWeddingByIdOutputModel>()
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.Expenses.Sum(e => e.Amount)));
        }
    }
}