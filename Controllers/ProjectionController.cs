using Microsoft.AspNetCore.Authorization;
using MediasAPI.Dtos;
using MediasAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using System.Security.Claims;
using MediasAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace MediasAPI.Controllers
{
    [ApiController]
    [Route("api/courses/{courseId}/projections")]
    [Authorize]
    public class ProjectionController : ControllerBase
    {
        private readonly IProjectionService _projectionService;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public ProjectionController(IProjectionService projectionService, IMapper mapper, AppDbContext context)
        {
            _projectionService = projectionService;
            _mapper = mapper;
            _context = context;
        }

        private async Task<bool> IsUserAuthorizedForCourse(long courseId)
        {
            var userIdFromToken = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdFromToken == null) return false;

            var course = await _context.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.Id == courseId);
            if (course == null) return false; // Ou talvez lançar uma exceção se o curso não for encontrado

            return course.UserId.ToString() == userIdFromToken;
        }

        /// <summary>
        /// Creates a new grade projection for a course.
        /// </summary>
        [HttpPost("create")]
        public async Task<ActionResult<ProjectionDTO>> CreateProjection(long courseId, [FromBody] StringRequestDTO projectionName)
        {
            if (!await IsUserAuthorizedForCourse(courseId)) return Forbid("Você não tem permissão para acessar este curso.");

            var projection = await _projectionService.CreateProjection(courseId, projectionName);
            var dto = _mapper.Map<ProjectionDTO>(projection);
            return CreatedAtAction(nameof(ShowProjections), new { courseId = courseId }, dto);
        }

        /// <summary>
        /// Lists all projections for a course.
        /// </summary>
        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<ProjectionDTO>>> ShowProjections(long courseId)
        {
            if (!await IsUserAuthorizedForCourse(courseId)) return Forbid("Você não tem permissão para acessar este curso.");

            var projections = await _projectionService.ListProjection(courseId);
            var dto = _mapper.Map<IEnumerable<ProjectionDTO>>(projections);
            return Ok(dto);
        }

        /// <summary>
        /// Updates the name of a projection.
        /// </summary>
        [HttpPatch("update/name/{id}")]
        public async Task<ActionResult<ProjectionDTO>> UpdateProjectionName(long courseId, long id, [FromBody] StringRequestDTO newProjectNameDto)
        {
            if (!await IsUserAuthorizedForCourse(courseId)) return Forbid("Você não tem permissão para acessar este curso.");

            var updatedProjection = await _projectionService.UpdateProjectionName(courseId, id, newProjectNameDto);
            var dto = _mapper.Map<ProjectionDTO>(updatedProjection);
            return Ok(dto);
        }

        /// <summary>
        /// Deletes a specific projection.
        /// </summary>
        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<ProjectionDTO>> DeleteProjection(long courseId, long id)
        {
            if (!await IsUserAuthorizedForCourse(courseId)) return Forbid("Você não tem permissão para acessar este curso.");

            var deletedProjection = await _projectionService.DeleteProjection(courseId, id);
            var dto = _mapper.Map<ProjectionDTO>(deletedProjection);
            return Ok(dto);
        }

        /// <summary>
        /// Deletes all projections for a course.
        /// </summary>
        [HttpDelete("delete/all")]
        public async Task<IActionResult> DeleteAllProjections(long courseId)
        {
            if (!await IsUserAuthorizedForCourse(courseId)) return Forbid("Você não tem permissão para acessar este curso.");

            await _projectionService.DeleteAllProjections(courseId);
            return NoContent();
        }
    }
}
