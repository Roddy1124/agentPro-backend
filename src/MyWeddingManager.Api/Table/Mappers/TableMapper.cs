using AutoMapper;
using MyWeddingManager.Application.Table.Contracts;

namespace MyWeddingManager.Application.Table.Mappers
{
    public class TableMapper : Profile
    {
        public TableMapper()
        {
            CreateMap<Domain.Entities.Table, TableOutputModel>();
        }
    }
}