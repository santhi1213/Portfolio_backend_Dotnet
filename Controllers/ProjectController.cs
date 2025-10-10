// using AuthApi.Models;
// using AuthApi.Services;
// using Microsoft.AspNetCore.Mvc;

// namespace AuthApi.Controllers
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     public class ProjectController : ControllerBase
//     {
//         private readonly ProjectService _projectService;

//         public ProjectController(ProjectService projectService)
//         {
//             _projectService = projectService;
//         }

//         // GET: api/project
//         [HttpGet]
//         public async Task<IActionResult> Get()
//         {
//             var projects = await _projectService.GetAsync();
//             return Ok(projects);
//         }

//         // POST: api/project
//         [HttpPost]
//         public async Task<IActionResult> Post([FromForm] ProjectCreateRequest request)
//         {
//             var project = new Project
//             {
//                 Title = request.Title,
//                 Description = request.Description,
//                 Category = request.Category,
//                 Github = request.Github,
//                 Live = request.Live,
//                 Featured = request.Featured,
//                 Technologies = request.Technologies ?? Array.Empty<string>()
//             };

//             if (request.ImageFile != null)
//             {
//                 using var ms = new MemoryStream();
//                 await request.ImageFile.CopyToAsync(ms);
//                 project.Image = Convert.ToBase64String(ms.ToArray());
//                 project.ImageContentType = request.ImageFile.ContentType;
//             }

//             var created = await _projectService.AddAsync(project);
//             return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
//         }

//         // PUT: api/project/{id}
//         [HttpPut("{id}")]
//         public async Task<IActionResult> Put(string id, [FromForm] ProjectCreateRequest request)
//         {
//             var project = new Project
//             {
//                 Title = request.Title,
//                 Description = request.Description,
//                 Category = request.Category,
//                 Github = request.Github,
//                 Live = request.Live,
//                 Featured = request.Featured,
//                 Technologies = request.Technologies ?? Array.Empty<string>()
//             };

//             if (request.ImageFile != null)
//             {
//                 using var ms = new MemoryStream();
//                 await request.ImageFile.CopyToAsync(ms);
//                 project.Image = Convert.ToBase64String(ms.ToArray());
//                 project.ImageContentType = request.ImageFile.ContentType;
//             }

//             var updated = await _projectService.UpdateAsync(id, project);
//             if (updated == null) return NotFound("Project not found");
//             return Ok(updated);
//         }

//         // DELETE: api/project/{id}
//         [HttpDelete("{id}")]
//         public async Task<IActionResult> Delete(string id)
//         {
//             var deleted = await _projectService.DeleteAsync(id);
//             if (!deleted) return NotFound("Project not found");
//             return NoContent();
//         }
//     }

//     public class ProjectCreateRequest
//     {
//         public string Title { get; set; } = string.Empty;
//         public string Description { get; set; } = string.Empty;
//         public string Category { get; set; } = "fullstack";
//         public string? Github { get; set; }
//         public string? Live { get; set; }
//         public bool Featured { get; set; } = false;
//         public string[]? Technologies { get; set; }
//         public IFormFile? ImageFile { get; set; } // Image upload
//     }
// }

using AuthApi.Models;
using AuthApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly ProjectService _projectService;
        private readonly ILogger<ProjectController> _logger;

        public ProjectController(ProjectService projectService, ILogger<ProjectController> logger)
        {
            _projectService = projectService;
            _logger = logger;
        }

        // GET: api/project
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var projects = await _projectService.GetAsync();
                return Ok(projects);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController.Get Error: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // POST: api/project
        [HttpPost]
        public async Task<IActionResult> Post([FromForm] ProjectCreateRequest request)
        {
            try
            {
                // ✅ Validation
                if (string.IsNullOrWhiteSpace(request.Title))
                    return BadRequest(new { error = "Title is required" });

                if (string.IsNullOrWhiteSpace(request.Description))
                    return BadRequest(new { error = "Description is required" });

                var project = new Project
                {
                    Title = request.Title,
                    Description = request.Description,
                    Category = request.Category ?? "fullstack",
                    Github = request.Github,
                    Live = request.Live,
                    Featured = request.Featured,
                    Technologies = request.Technologies ?? Array.Empty<string>()
                };

                // ✅ Handle image upload
                if (request.ImageFile != null && request.ImageFile.Length > 0)
                {
                    if (request.ImageFile.Length > 10485760) // 10MB limit
                        return BadRequest(new { error = "Image file size must be less than 10MB" });

                    using var ms = new MemoryStream();
                    await request.ImageFile.CopyToAsync(ms);
                    project.Image = Convert.ToBase64String(ms.ToArray());
                    project.ImageContentType = request.ImageFile.ContentType;
                }

                var created = await _projectService.AddAsync(project);
                return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController.Post Error: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // PUT: api/project/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromForm] ProjectCreateRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest(new { error = "ID is required" });

                var project = new Project
                {
                    Title = request.Title,
                    Description = request.Description,
                    Category = request.Category ?? "fullstack",
                    Github = request.Github,
                    Live = request.Live,
                    Featured = request.Featured,
                    Technologies = request.Technologies ?? Array.Empty<string>()
                };

                // ✅ Handle image upload
                if (request.ImageFile != null && request.ImageFile.Length > 0)
                {
                    if (request.ImageFile.Length > 10485760) // 10MB limit
                        return BadRequest(new { error = "Image file size must be less than 10MB" });

                    using var ms = new MemoryStream();
                    await request.ImageFile.CopyToAsync(ms);
                    project.Image = Convert.ToBase64String(ms.ToArray());
                    project.ImageContentType = request.ImageFile.ContentType;
                }

                var updated = await _projectService.UpdateAsync(id, project);
                if (updated == null)
                    return NotFound(new { error = "Project not found" });

                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController.Put Error: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // DELETE: api/project/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return BadRequest(new { error = "ID is required" });

                var deleted = await _projectService.DeleteAsync(id);
                if (!deleted)
                    return NotFound(new { error = "Project not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError($"ProjectController.Delete Error: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }

    // ✅ DTO for project creation/update
    public class ProjectCreateRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Category { get; set; } = "fullstack";
        public string? Github { get; set; }
        public string? Live { get; set; }
        public bool Featured { get; set; } = false;
        public string[]? Technologies { get; set; }
        public IFormFile? ImageFile { get; set; } // Image upload
    }
}
