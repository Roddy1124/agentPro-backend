using AutoMapper;
using MyWeddingManager.Application.Guest.Contracts;

namespace MyWeddingManager.Application.Guest.Mappers
{
    public class GuestMapper : Profile
    {
        public GuestMapper()
        {
            CreateMap<Domain.Entities.Guest, GuestOutputModel>();
        }
    }
}