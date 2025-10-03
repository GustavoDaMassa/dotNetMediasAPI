using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using MediasAPI.Dtos;
using MediasAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MediasAPI.Controllers
{
    [ApiController]
    [Route("api/users/{userId}/courses")]
    [Authorize]
    public class CourseController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ICourseService _courseService;

        public CourseController(IMapper mapper, ICourseService courseService)
        {
            _mapper = mapper;
            _courseService = courseService;
        }

        /// Criar curso
        [HttpPost("create")]
        public async Task<ActionResult<CourseDTO>> CreateCourse(long userId, [FromBody] RequestCourseDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _courseService.CreateCourse(userId, dto);
            var response = _mapper.Map<CourseDTO>(course);
            return CreatedAtAction(nameof(ShowCourses), new { userId }, response);
        }

        /// Listar cursos de um usuário
    [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<CourseDTO>>> ShowCourses(long userId)
        {
            var courses = await _courseService.ListCourses(userId);
            var response = _mapper.Map<IEnumerable<CourseDTO>>(courses);
            return Ok(response);
        }

        /// Atualizar nome do curso
    [HttpPatch("update/name/{id}")]
        public async Task<ActionResult<CourseDTO>> UpdateCourseName(long userId, long id, [FromBody] StringRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedCourse = await _courseService.UpdateCourseName(userId, id, dto);
            return Ok(_mapper.Map<CourseDTO>(updatedCourse));
        }

        /// Alterar método de cálculo
    [HttpPatch("update/method/{id}")]
        public async Task<ActionResult<CourseDTO>> UpdateCourseMethod(long userId, long id, [FromBody] StringRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedCourse = await _courseService.UpdateCourseAverageMethod(userId, id, dto);
            return Ok(_mapper.Map<CourseDTO>(updatedCourse));
        }

        /// Alterar nota de corte
    [HttpPatch("update/cutoffgrade/{id}")]
        public async Task<ActionResult<CourseDTO>> UpdateCourseCutOffGrade(long userId, long id, [FromBody] DoubleRequestDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedCourse = await _courseService.UpdateCourseCutOffGrade(userId, id, dto);
            return Ok(_mapper.Map<CourseDTO>(updatedCourse));
        }

        /// Deletar curso
    [HttpDelete("delete/{id}")]
        public async Task<ActionResult<CourseDTO>> DeleteCourse(long userId, long id)
        {
            var deletedCourse = await _courseService.DeleteCourse(userId, id);
            return Ok(_mapper.Map<CourseDTO>(deletedCourse));
        }
    }
}
