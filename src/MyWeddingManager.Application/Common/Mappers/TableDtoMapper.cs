
using AutoMapper;

using MyWeddingManager.Application.Common.Dtos;
using MyWeddingManager.Domain.Entities;

namespace MyWeddingManager.Application.Common.Mappers
{
    public class TableDtoMapper : Profile
    {
        public TableDtoMapper()
        {
            CreateMap<Table, TableDto>();
        }
    }
}