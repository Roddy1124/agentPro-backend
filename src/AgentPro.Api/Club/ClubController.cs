using AgentPro_backend.Club.Commands;
using AgentPro_backend.Club.Contracts;
using AgentPro_backend.Club.Queries;
using FootballApi.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AgentPro_backend.Club;

[ApiController]
[Route("api/clubs")]
public class ClubController(IMediator mediator, IFootballApiService footballApiService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ClubOutputModel>>> GetAllClubs()
    {
        var clubs = await mediator.Send(new GetAllClubs.Query());
        
        return Ok(clubs);
    }
    
    [HttpGet("external/{externalId:int}")]
    public async Task<IActionResult> GetClubById(int externalId)
    {
        var apiResponse = await footballApiService.GetTeamById(externalId);

        if (apiResponse.Response.Count == 0)
        {
            return NotFound("Clubs introuvables.");
        }

        return Ok(apiResponse);
    }
    
    [HttpGet("external/search")]
    public async Task<IActionResult> SearchClubs([FromQuery] string name)
    {
        var apiResponse = await footballApiService.SearchTeams(name);

        if (apiResponse.Response.Count == 0)
        {
            return NotFound("Clubs introuvables.");
        }

        return Ok(apiResponse);
    }
    
    [HttpPost]
    public async Task<ActionResult<ClubOutputModel>>  AddClub([FromBody] ClubInputModel inputModel)
    {
        var club = await mediator.Send(new AddClub.Command(inputModel));
            
        return Ok(club);
    }
    
    [HttpPost("external/{externalId:int}")]
    public async Task<ActionResult<ClubOutputModel>>  ImportClub(int externalId)
    {
        var club = await mediator.Send(new ImportClubByExternalId.Command(externalId));
            
        return Ok(club);
    }
    
    [HttpPut("{id}")]
    public async Task<ActionResult<ClubOutputModel>>  UpdateClub(string id, [FromBody]ClubInputModel inputModel)
    {
        var player = await mediator.Send(new UpdateClubById.Command(id, inputModel));
            
        return Ok(player);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClub(string id)
    {
        await mediator.Send(new DeleteClubById.Command(id));

        return NoContent();
    }
}