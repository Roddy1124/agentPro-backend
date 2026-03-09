using AutoMapper;
using MyWeddingManager.Application.Common.Dtos;
using MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Contracts;
using MyWeddingManager.Domain.Entities;
using MyWeddingManager.Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace src.MyWeddingManager.Application.Wedding.Queries.GetWedding
{
    public class GetWeddingByIdHandler
    {
        private readonly IWeddingRepository weddingRepository;
        private readonly IMapper Mapper;


        public GetWeddingByIdHandler(IWeddingRepository weddingRepository, IMapper mapper, ILogger<GetWeddingByIdHandler> logger)
        {
            this.weddingRepository = weddingRepository;
            this.Mapper = mapper;

        }

        public async Task<GetWeddingByIdOutput> HandleAsync(int id)
        {

            var wedding = await weddingRepository.GetWeddingById(id);
            if (wedding == null)
                return null!;

            return Mapper.Map<GetWeddingByIdOutput>(wedding);
        }
    }
}