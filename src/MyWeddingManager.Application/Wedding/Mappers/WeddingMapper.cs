using AutoMapper;
using MyWeddingManager.Application.Wedding.Contracts;

namespace MyWeddingManager.Application.Wedding.Mappers
{
    public class WeddingMapper : Profile
    {
        public WeddingMapper()
        {
            CreateMap<Domain.Entities.Wedding, WeddingOutputModel>();
        }
    }
}