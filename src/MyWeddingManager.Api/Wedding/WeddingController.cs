
using MediatR;
using Microsoft.AspNetCore.Mvc;
using myWeddingManager_backend.Wedding.Commands;
using myWeddingManager_backend.Wedding.Contracts;
using myWeddingManager_backend.Wedding.Queries;

namespace myWeddingManager_backend.Wedding
{
    [ApiController]
    [Route("api/weddings")]
    public class WeddingController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<ActionResult<GetWeddingByIdOutputModel>> GetWeddingById([FromRoute] string id)
        {
            var wedding = await mediator.Send(new GetWeddingById.Query(id));
            
            return Ok(wedding);
        }
        
        [HttpPost]
        public async Task<ActionResult<WeddingOutputModel>>  CreateWedding([FromBody] WeddingInputModel inputModel)
        {
            var wedding = await mediator.Send(new CreateWedding.Command(inputModel));
            
            return Ok(wedding);
        }

    }
}