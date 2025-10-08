using Microsoft.AspNetCore.Mvc;
using AuthApi.Models;      // ✅ FIXED — changed from YourApp.Models
using AuthApi.Services;    // ✅ FIXED — changed from YourApp.Services

namespace AuthApi.Controllers  // ✅ FIXED — changed from YourApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AboutController : ControllerBase
    {
        private readonly AboutService _aboutService;

        public AboutController(AboutService aboutService)
        {
            _aboutService = aboutService;
        }

        // GET: api/about
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var about = await _aboutService.GetAsync();
            if (about == null)
                return NotFound("No About info found.");
            return Ok(about);
        }

        // POST: api/about
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] About about)
        {
            var created = await _aboutService.AddAsync(about);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // PUT: api/about
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] About about)
        {
            var updated = await _aboutService.UpdateAsync(about);
            if (updated == null)
                return NotFound("About info not found to update.");

            return Ok(updated);
        }
    }
}
