using AuthApi.Models;
using AuthApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillController : ControllerBase
    {
        private readonly SkillService _skillService;

        public SkillController(SkillService skillService)
        {
            _skillService = skillService;
        }

        // ✅ GET: api/skill
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var skills = await _skillService.GetAllAsync();
            return Ok(skills);
        }

        // ✅ GET: api/skill/{id}
        [HttpGet("{id:length(24)}")]
        public async Task<IActionResult> GetById(string id)
        {
            var skill = await _skillService.GetByIdAsync(id);
            if (skill == null)
                return NotFound("Skill not found");
            return Ok(skill);
        }

        // ✅ POST: api/skill
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Skill skill)
        {
            await _skillService.AddAsync(skill);
            return CreatedAtAction(nameof(GetById), new { id = skill.Id }, skill);
        }

        // ✅ PUT: api/skill/{id}
        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, [FromBody] Skill skill)
        {
            var updated = await _skillService.UpdateAsync(id, skill);
            if (updated == null)
                return NotFound("Skill not found");
            return Ok(updated);
        }

        // ✅ DELETE: api/skill/{id}
        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            var deleted = await _skillService.DeleteAsync(id);
            if (!deleted)
                return NotFound("Skill not found");
            return NoContent();
        }
    }
}
