using AgentPro_backend.PlayerContract.Contracts;
using AgentPro_backend.PlayerContract.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AgentPro_backend.PlayerContract;

[ApiController]
[Route("api/contracts")]
public class PlayerContractController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<ActionResult<PlayerContractOutputModel>> GetPlayerContractById([FromRoute] string id)
    {
        var contract = await mediator.Send(new GetPlayerContractById.Query(id));
            
        return Ok(contract);
    }
}