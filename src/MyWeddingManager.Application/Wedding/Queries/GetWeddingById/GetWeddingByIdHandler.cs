using AutoMapper;
using Microsoft.Extensions.Logging;
using MyWeddingManager.Application.Wedding.Queries.GetWeddingById.Contracts;
using MyWeddingManager.Infrastructure.Interfaces;

namespace MyWeddingManager.Application.Wedding.Queries.GetWeddingById
{
    public class GetWeddingByIdHandler
    {
        private readonly IWeddingRepository _weddingRepository;
        private readonly IMapper _mapper;


        public GetWeddingByIdHandler(IWeddingRepository weddingRepository, IMapper mapper, ILogger<GetWeddingByIdHandler> logger)
        {
            _weddingRepository = weddingRepository;
            _mapper = mapper;

        }

        public async Task<GetWeddingByIdOutputModel> HandleAsync(int id)
        {

            var wedding = await _weddingRepository.GetWeddingById(id);
            if (wedding == null)
                return null!;

            return _mapper.Map<GetWeddingByIdOutputModel>(wedding);
        }
    }
}