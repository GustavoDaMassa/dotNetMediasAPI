using Microsoft.AspNetCore.Authorization;
using MediasAPI.Dtos;
using MediasAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;

namespace MediasAPI.Controllers
{
    [ApiController]
    [Route("api/courses/{courseId}/projections")]
    [Authorize]
    public class ProjectionController : ControllerBase
    {
        private readonly IProjectionService _projectionService;
        private readonly IMapper _mapper; // AutoMapper

        public ProjectionController(IProjectionService projectionService, IMapper mapper)
        {
            _projectionService = projectionService;
            _mapper = mapper;
        }

        /// Criar projeção
    [HttpPost("create")]
        public ActionResult<ProjectionDTO> CreateProjection(long courseId, [FromBody] StringRequestDTO projectionName)
        {
            var projection = _projectionService.CreateProjection(courseId, projectionName);
            var dto = _mapper.Map<ProjectionDTO>(projection);
            return CreatedAtAction(nameof(ShowProjections), new { courseId = courseId }, dto);
        }

        /// Listar projeções
    [HttpGet("list")]
        public ActionResult<IEnumerable<ProjectionDTO>> ShowProjections(long courseId)
        {
            var projections = _projectionService.ListProjection(courseId);
            var dto = _mapper.Map<ProjectionDTO>(projections);
            return Ok(dto);
        }

        /// Atualizar nome da projeção
    [HttpPatch("update/name/{id}")]
        public ActionResult<ProjectionDTO> UpdateProjectionName(long courseId, long id, [FromBody] StringRequestDTO newProjectNameDto)
        {
            var updatedProjection = _projectionService.UpdateProjectionName(courseId, id, newProjectNameDto);
            var dto = _mapper.Map<ProjectionDTO>(updatedProjection); // AutoMapper
            return Ok(dto);
        }

        /// Deletar projeção
    [HttpDelete("delete/{id}")]
        public ActionResult<ProjectionDTO> DeleteProjection(long courseId, long id)
        {
            var deletedProjection = _projectionService.DeleteProjection(courseId, id);
            var dto = _mapper.Map<ProjectionDTO>(deletedProjection);
            return Ok(dto);
        }

        /// Deletar todas as projeções
    [HttpDelete("delete/all")]
        public IActionResult DeleteAllProjections(long courseId)
        {
            _projectionService.DeleteAllProjections(courseId);
            return NoContent(); // 204, equivalente a void
        }
    }
}
