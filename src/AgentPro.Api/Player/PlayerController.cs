using AgentPro_backend.Common.Responses;
using AgentPro_backend.Player.Commands;
using AgentPro_backend.Player.Contracts;
using AgentPro_backend.Player.Queries;
using FootballApi.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace AgentPro_backend.Player
{
    [ApiController]
    [Route("api/players")]
    public class PlayerController(IMediator mediator, IFootballApiService footballApiService) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<PlayerOutputModel>>> GetAllClubs()
        {
            var players = await mediator.Send(new GetAllPlayers.Query());
        
            return Ok(players);
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<GetPlayerByIdOutputModel>>> GetPlayerById([FromRoute] string id)
        {
            var player = await mediator.Send(new GetPlayerById.Query(id));
            
            var response = new ApiResponse<GetPlayerByIdOutputModel>
            {
                Success = true,
                Message = "Player retrieved successfully",
                Data = player,
                Errors = new List<string>()
            };

            return Ok(response);
        }
        
        [HttpGet("external/{externalId:int}")]
        public async Task<IActionResult> GetPlayer(int externalId)
        {
            var apiResponse = await footballApiService.GetPlayerById(externalId);

            if (apiResponse.Response.Count == 0)
            {
                return NotFound("Joueur introuvable.");
            }

            return Ok(apiResponse);
        }
        
        [HttpGet("external/search")]
        public async Task<IActionResult> SearchPlayers([FromQuery] string name)
        {
            var apiResponse = await footballApiService.SearchPlayers(name);

            if (apiResponse.Response.Count == 0)
            {
                return NotFound("Joueurs introuvables.");
            }

            return Ok(apiResponse);
        }
        
        [HttpPost]
        public async Task<ActionResult<PlayerOutputModel>>  AddPlayer([FromBody] PlayerInputModel inputModel)
        {
            var player = await mediator.Send(new AddPlayer.Command(inputModel));
            
            return Ok(player);
        }
        
        [HttpPost("external/{externalId:int}")]
        public async Task<ActionResult<PlayerOutputModel>>  ImportPlayer(int externalId)
        {
            var player = await mediator.Send(new ImportPlayerByExternalId.Command(externalId));
            
            return Ok(player);
        }
        
        [HttpPut("{id}")]
        public async Task<ActionResult<PlayerOutputModel>>  UpdatePlayer(string id, [FromBody]PlayerInputModel inputModel)
        {
            var player = await mediator.Send(new UpdatePlayerById.Command(id, inputModel));
            
            return Ok(player);
        }
        
        [HttpPut("{id}/transfer")]
        public async Task<ActionResult<PlayerOutputModel>> TransferPlayer(string id, [FromQuery] string clubId)
        {
            var player = await mediator.Send(
                new TransferPlayer.Command(id, clubId));

            return Ok(player);
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayer(string id)
        {
            await mediator.Send(new DeletePlayerById.Command(id));

            return NoContent();
        }

    }
}