using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediasAPI.Services.Interfaces;
using MediasAPI.Dtos;
using AutoMapper;
using System.Linq;


namespace MediasAPI.Controllers
{
    [ApiController]
    [Route("api/projections/{projectionId}/assessment")]
    [Authorize]
    public class AssessmentController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IAssessmentService _assessmentService;

        public AssessmentController(IMapper mapper, IAssessmentService assessmentService)
        {
            _mapper = mapper;
            _assessmentService = assessmentService;
        }

        /// <summary>
        /// Inserir nota
        /// Posta a nota adquirida. Automaticamente a média final é calculada juntamente com
        /// o quanto de pontuação ainda falta em cada avaliação ainda não realizada para atingir a nota de corte.
        /// </summary>
    [HttpPatch("update/grade/{id}")]
        public ActionResult<AssessmentDTO> InsertGrade(long projectionId, long id, [FromBody] DoubleRequestDTO gradeDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var assessment = _assessmentService.InsertGrade(projectionId, id, gradeDto);
            return Ok(_mapper.Map<AssessmentDTO>(assessment));
        }

        /// <summary>
        /// Listar avaliações
        /// Lista todas as avaliações de uma projeção.
        /// </summary>
    [HttpGet("list")]
        public ActionResult<List<AssessmentDTO>> ShowAssessment(long projectionId)
        {
            var assessments = _assessmentService.ListAssessment(projectionId);
            return Ok(assessments);
        }
    }
}
