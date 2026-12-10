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
        public async Task<ActionResult<ApiResponse<List<PlayerOutputModel>>>> GetAllPlayers()
        {
            try
            {
                var players = await mediator.Send(new GetAllPlayers.Query());
                return Ok(new ApiResponse<List<PlayerOutputModel>>(players));
            }
            catch (Exception e)
            {
                return BadRequest(new ApiResponse<List<PlayerOutputModel>>(e));
            }
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<GetPlayerByIdOutputModel>>> GetPlayerById([FromRoute] string id)
        {
            try
            {
                var player = await mediator.Send(new GetPlayerById.Query(id));
                return Ok(new ApiResponse<GetPlayerByIdOutputModel>(player));
            }
            catch (Exception e)
            {
               return BadRequest(new ApiResponse<GetPlayerByIdOutputModel>(e));
            }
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
        public async Task<ActionResult<ApiResponse<PlayerOutputModel>>> AddPlayer([FromBody] PlayerInputModel inputModel)
        {
            try
            {
                var player = await mediator.Send(new AddPlayer.Command(inputModel));
                return Ok(new ApiResponse<PlayerOutputModel>(player));
            }
            catch (Exception e)
            {
                return BadRequest(new ApiResponse<PlayerOutputModel>(e));
            }
        }
        
        [HttpPost("external/{externalId:int}")]
        public async Task<ActionResult<ApiResponse<PlayerOutputModel>>> ImportPlayer(int externalId)
        {
            try
            {
                var player = await mediator.Send(new ImportPlayerByExternalId.Command(externalId));
                return Ok(new ApiResponse<PlayerOutputModel>(player));
            }
            catch (Exception e)
            {
                return BadRequest(new ApiResponse<PlayerOutputModel>(e));
            }
        }
        
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<UpdatePlayerOutputModel>>> UpdatePlayer(string id, [FromBody]UpdatePlayerInputModel inputModel)
        {
            try
            {
                var player = await mediator.Send(new UpdatePlayerById.Command(id, inputModel));
            
                return Ok(new ApiResponse<UpdatePlayerOutputModel>(player));
            }
            catch (Exception e)
            {
              return BadRequest(new ApiResponse<UpdatePlayerOutputModel>(e));
            }
        }
        
        [HttpPut("{id}/transfer")]
        public async Task<ActionResult<ApiResponse<PlayerOutputModel>>> TransferPlayer(string id, [FromQuery] string clubId)
        {
            try
            {
                var player = await mediator.Send(new TransferPlayer.Command(id, clubId));

                return Ok(new ApiResponse<PlayerOutputModel>(player));
            }
            catch (Exception e)
            {
                return BadRequest(new ApiResponse<PlayerOutputModel>(e));
            }
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayer(string id)
        {
            try
            {
                await mediator.Send(new DeletePlayerById.Command(id));
                return NoContent();
            }
            catch (Exception e)
            {
               return BadRequest(e);
            }
        }
    }
}