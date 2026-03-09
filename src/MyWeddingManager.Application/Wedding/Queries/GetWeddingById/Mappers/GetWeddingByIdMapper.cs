using AutoMapper;
using MyWeddingManager.Application.Common.Dtos;
using MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Contracts;
using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Mappers
{
    public class GetWeddingByIdMapper : Profile
    {
        public GetWeddingByIdMapper()
        {
            CreateMap<Domain.Wedding, GetWeddingByIdOutput>()
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.Expenses.Sum(e => e.Amount)))
                .ForMember(dest => dest.Guests, opt => opt.MapFrom(src => src.Guests))
                .ForMember(dest => dest.Expenses, opt => opt.MapFrom(src => src.Expenses));
        }
    }
}