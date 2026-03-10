using AutoMapper;
using MyWeddingManager.Application.Common.Dtos;

namespace MyWeddingManager.Application.Common.Mappers
{
    public class WeddingDtoMapper : Profile
    {
        public WeddingDtoMapper()
        {
            CreateMap<Domain.Wedding, WeddingDto>();
        }
    }
}