using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AuthApi.Models;
using AuthApi.Services;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly ProjectService _projectService;

        public ProjectController(ProjectService projectService)
        {
            _projectService = projectService;
        }

        // GET: api/project
        [HttpGet]
        public async Task<IActionResult> GetAllProjects()
        {
            try
            {
                var projects = await _projectService.GetAllAsync();
                return Ok(projects);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching projects", error = ex.Message });
            }
        }

        // GET: api/project/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProjectById(string id)
        {
            try
            {
                var project = await _projectService.GetByIdAsync(id);
                if (project == null)
                {
                    return NotFound(new { message = "Project not found" });
                }
                return Ok(project);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching project", error = ex.Message });
            }
        }

        // POST: api/project
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddProject([FromForm] ProjectDto projectDto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(projectDto.Title) || string.IsNullOrWhiteSpace(projectDto.Description))
                {
                    return BadRequest(new { message = "Title and Description are required" });
                }

                // Handle image upload
                string imageBase64 = null;
                string contentType = null;

                if (projectDto.ImageFile != null && projectDto.ImageFile.Length > 0)
                {
                    // Validate file type
                    var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp" };
                    if (!allowedTypes.Contains(projectDto.ImageFile.ContentType.ToLower()))
                    {
                        return BadRequest(new { message = "Invalid file type. Only JPEG, PNG, GIF, and WebP are allowed." });
                    }

                    // Validate file size (max 5MB)
                    if (projectDto.ImageFile.Length > 5 * 1024 * 1024)
                    {
                        return BadRequest(new { message = "File size must not exceed 5MB" });
                    }

                    // Convert to base64
                    using (var memoryStream = new MemoryStream())
                    {
                        await projectDto.ImageFile.CopyToAsync(memoryStream);
                        var imageBytes = memoryStream.ToArray();
                        imageBase64 = Convert.ToBase64String(imageBytes);
                        contentType = projectDto.ImageFile.ContentType;
                    }
                }

                var project = new Project
                {
                    Title = projectDto.Title,
                    Description = projectDto.Description,
                    Image = imageBase64,
                    ImageContentType = contentType,
                    Technologies = projectDto.Technologies ?? new List<string>(),
                    Category = projectDto.Category,
                    Github = projectDto.Github,
                    Live = projectDto.Live,
                    Featured = projectDto.Featured
                };

                await _projectService.CreateAsync(project);
                return Ok(new { message = "Project added successfully", project });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating project", error = ex.Message });
            }
        }

        // PUT: api/project/{id}
        // [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject(string id, [FromForm] ProjectDto projectDto)
        {
            try
            {
                var existingProject = await _projectService.GetByIdAsync(id);
                if (existingProject == null)
                {
                    return NotFound(new { message = "Project not found" });
                }

                // Handle image upload if new image is provided
                string imageBase64 = existingProject.Image;
                string contentType = existingProject.ImageContentType;

                if (projectDto.ImageFile != null && projectDto.ImageFile.Length > 0)
                {
                    // Validate file type
                    var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp" };
                    if (!allowedTypes.Contains(projectDto.ImageFile.ContentType.ToLower()))
                    {
                        return BadRequest(new { message = "Invalid file type. Only JPEG, PNG, GIF, and WebP are allowed." });
                    }

                    // Validate file size (max 5MB)
                    if (projectDto.ImageFile.Length > 5 * 1024 * 1024)
                    {
                        return BadRequest(new { message = "File size must not exceed 5MB" });
                    }

                    // Convert to base64
                    using (var memoryStream = new MemoryStream())
                    {
                        await projectDto.ImageFile.CopyToAsync(memoryStream);
                        var imageBytes = memoryStream.ToArray();
                        imageBase64 = Convert.ToBase64String(imageBytes);
                        contentType = projectDto.ImageFile.ContentType;
                    }
                }

                var project = new Project
                {
                    Id = id,
                    Title = projectDto.Title,
                    Description = projectDto.Description,
                    Image = imageBase64,
                    ImageContentType = contentType,
                    Technologies = projectDto.Technologies ?? new List<string>(),
                    Category = projectDto.Category,
                    Github = projectDto.Github,
                    Live = projectDto.Live,
                    Featured = projectDto.Featured
                };

                await _projectService.UpdateAsync(id, project);
                return Ok(new { message = "Project updated successfully", project });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating project", error = ex.Message });
            }
        }

        // DELETE: api/project/{id}
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(string id)
        {
            try
            {
                var project = await _projectService.GetByIdAsync(id);
                if (project == null)
                {
                    return NotFound(new { message = "Project not found" });
                }

                await _projectService.DeleteAsync(id);
                return Ok(new { message = "Project deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting project", error = ex.Message });
            }
        }
    }
}