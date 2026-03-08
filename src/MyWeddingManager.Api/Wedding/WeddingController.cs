using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using src.MyWeddingManager.Application.Wedding;

namespace myWeddingManager_backend.Wedding
{
    [ApiController]
    [Route("api/weddings")]
    public class WeddingController : ControllerBase
    {
        private readonly WeddingProcessor weddingProcessor;

        public WeddingController(WeddingProcessor weddingProcessor)
        {
            this.weddingProcessor = weddingProcessor;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWeddingById(int id)
        {
            var wedding = await weddingProcessor.GetWeddingByIdHandler.HandleAsync(id);

            if (wedding == null)
            {
                return NotFound();
            }

            return Ok(wedding);
        }

    }
}