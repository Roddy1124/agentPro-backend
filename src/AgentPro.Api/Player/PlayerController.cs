using AgentPro_backend.FootballApiService.Interfaces;
using AgentPro_backend.Player.Commands;
using AgentPro_backend.Player.Contracts;
using AgentPro_backend.Player.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace AgentPro_backend.Player
{
    [ApiController]
    [Route("api/players")]
    public class PlayerController(IMediator mediator, IFootballApiService footballApiService) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<ActionResult<GetPlayerByIdOutputModel>> GetPlayerById([FromRoute] string id)
        {
            var player = await mediator.Send(new GetPlayerById.Query(id));
            
            return Ok(player);
        }
        
        [HttpGet("external/{playerId:int}")]
        public async Task<IActionResult> GetPlayer(int playerId, [FromQuery] int season)
        {
            var player = await footballApiService.GetPlayerById(playerId, season);

            if (player == null || player.Response == null || player.Response.Count == 0)
            {
                return NotFound("Joueur introuvable.");
            }

            return Ok(player);
        }
        
        [HttpGet("external/search")]
       
        public async Task<IActionResult> SearchPlayers([FromQuery] string name)
        {
            var player = await footballApiService.SearchPlayer(name);

            if (player == null || player.Response == null || player.Response.Count == 0)
            {
                return NotFound("Joueur introuvable.");
            }

            return Ok(player);
        }
        
        [HttpPost]
        public async Task<ActionResult<PlayerOutputModel>>  AddPlayer([FromBody] PlayerInputModel inputModel)
        {
            var player = await mediator.Send(new AddPlayer.Command(inputModel));
            
            return Ok(player);
        }
        
        [HttpPut("{id}")]
        public async Task<ActionResult<PlayerOutputModel>>  UpdatePlayer(string id, [FromBody]PlayerInputModel inputModel)
        {
            var player = await mediator.Send(new UpdatePlayerById.Command(id, inputModel));
            
            return Ok(player);
        }

    }
}