
using AutoMapper;
using MyWeddingManager.Application.Common.Dtos;
using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Application.Common.Mappers
{
    public class GuestDtoMapper : Profile
    {
        public GuestDtoMapper()
        {
            CreateMap<Guest, GuestDto>();
        }
    }
}