using AuthApi.Models;
using AuthApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController : ControllerBase
    {
        private readonly ContactService _contactService;

        public ContactController(ContactService contactService)
        {
            _contactService = contactService;
        }

        // ✅ GET: api/contact
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var contact = await _contactService.GetAsync();
            if (contact == null)
                return NotFound("Contact info not found.");
            return Ok(contact);
        }

        // ✅ POST: api/contact  → Create new contact info (if none exists)
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Contact contact)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _contactService.GetAsync();
            if (existing != null)
                return Conflict("Contact info already exists. Use PUT to update it.");

            var created = await _contactService.AddAsync(contact);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // ✅ PUT: api/contact  → Update existing contact info
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] Contact contact)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _contactService.UpdateAsync(contact);
            return Ok(updated);
        }
    }
}
