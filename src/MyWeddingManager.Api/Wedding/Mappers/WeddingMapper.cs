using AutoMapper;
using myWeddingManager_backend.Wedding.Contracts;

namespace myWeddingManager_backend.Wedding.Mappers
{
    public class WeddingMapper : Profile
    {
        public WeddingMapper()
        {
            CreateMap<MyWeddingManager.Domain.Entities.Wedding, WeddingOutputModel>();
            CreateMap<WeddingInputModel, MyWeddingManager.Domain.Entities.Wedding>();
            CreateMap<MyWeddingManager.Domain.Entities.Wedding, GetWeddingByIdOutputModel>()
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.Expenses.Sum(e => e.Amount)));
        }
    }
}