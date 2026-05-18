
using Microsoft.AspNetCore.Mvc;
using MyWeddingManager.Application.Wedding;

namespace myWeddingManager_backend.Wedding
{
    [ApiController]
    [Route("api/weddings")]
    public class WeddingController(WeddingProcessor weddingProcessor) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWeddingById([FromRoute] int id)
        {
            var wedding = await weddingProcessor.GetWeddingByIdHandler.HandleAsync(id);
            
            return Ok(wedding);
        }

    }
}