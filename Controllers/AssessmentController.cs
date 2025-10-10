using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediasAPI.Services.Interfaces;
using MediasAPI.Dtos;
using AutoMapper;
using System.Security.Claims;
using MediasAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace MediasAPI.Controllers
{
    [ApiController]
    [Route("api/projections/{projectionId}/assessment")]
    [Authorize]
    public class AssessmentController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IAssessmentService _assessmentService;
        private readonly AppDbContext _context;

        public AssessmentController(IMapper mapper, IAssessmentService assessmentService, AppDbContext context)
        {
            _mapper = mapper;
            _assessmentService = assessmentService;
            _context = context;
        }

        private async Task<bool> IsUserAuthorizedForProjection(long projectionId)
        {
            var userIdFromToken = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdFromToken == null) return false;

            var projection = await _context.Projections
                .AsNoTracking()
                .Include(p => p.Course)
                .FirstOrDefaultAsync(p => p.Id == projectionId);

            if (projection == null) return false;

            return projection.Course.UserId.ToString() == userIdFromToken;
        }

        /// <summary>
        /// Submits a grade for a specific assessment. This automatically recalculates the final grade for the projection and the required grades for all other ungraded assessments.
        /// </summary>
        [HttpPatch("update/grade/{id}")]
        public async Task<ActionResult<AssessmentDTO>> InsertGrade(long projectionId, long id, [FromBody] DoubleRequestDTO gradeDto)
        {
            if (!await IsUserAuthorizedForProjection(projectionId)) return Forbid("Você não tem permissão para acessar esta projeção.");
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var assessment = await _assessmentService.InsertGrade(projectionId, id, gradeDto);
            return Ok(_mapper.Map<AssessmentDTO>(assessment));
        }

        /// <summary>
        /// Lists all assessments within a projection.
        /// </summary>
        [HttpGet("list")]
        public async Task<ActionResult<List<AssessmentDTO>>> ShowAssessment(long projectionId)
        {
            if (!await IsUserAuthorizedForProjection(projectionId)) return Forbid("Você não tem permissão para acessar esta projeção.");

            var assessments = await _assessmentService.ListAssessment(projectionId);
            var assessmentDtos = _mapper.Map<List<AssessmentDTO>>(assessments);
            return Ok(assessmentDtos);
        }
    }
}
