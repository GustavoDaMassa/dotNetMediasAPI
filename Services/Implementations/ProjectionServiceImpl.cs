using MediasAPI.Data;
using MediasAPI.Dtos;
using MediasAPI.Exceptions;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediasAPI.Services.Impl
{
    public class ProjectionServiceImpl : IProjectionService
    {
        private readonly IAssessmentService _assessmentService;
        private readonly AppDbContext _context;

        public ProjectionServiceImpl(IAssessmentService assessmentService, AppDbContext context)
        {
            _assessmentService = assessmentService;
            _context = context;
        }

        public async Task<Projection> CreateProjection(long courseId, StringRequestDTO projectionName)
        {
            await ValidateCourseAsync(courseId);
            var course = await _context.Courses.FindAsync(courseId);

            if (await _context.Projections.AnyAsync(p => p.Course == course && p.Name == projectionName.String))
                throw new DataIntegrityException(projectionName.String);

            var projection = new Projection
            {
                Course = course,
                Name = projectionName.String
            };

            await _context.Projections.AddAsync(projection);
            await _context.SaveChangesAsync();

            await _assessmentService.CreateAssessment(projection);

            return projection;
        }

        public async Task<List<Projection>> ListProjection(long courseId)
        {
            await ValidateCourseAsync(courseId);
            var course = await _context.Courses.FindAsync(courseId);
            return await _context.Projections.Where(p => p.Course == course).ToListAsync();
        }

        public async Task<Projection> UpdateProjectionName(long courseId, long id, StringRequestDTO newProjectionName)
        {
            await ValidateCourseAsync(courseId);
            var course = await _context.Courses.FindAsync(courseId);

            if (await _context.Projections.AnyAsync(p => p.Course == course && p.Name == newProjectionName.String))
                throw new DataIntegrityException(newProjectionName.String);

            var projection = await _context.Projections
                .FirstOrDefaultAsync(p => p.Course == course && p.Id == id)
                ?? throw new NotFoundArgumentException($"Projection id {id} not found for the course id {courseId}");

            projection.Name = newProjectionName.String;
            _context.Projections.Update(projection);
            await _context.SaveChangesAsync();

            return projection;
        }

        public async Task<Projection> DeleteProjection(long courseId, long id)
        {
            await ValidateCourseAsync(courseId);
            var course = await _context.Courses.FindAsync(courseId);

            var projection = await _context.Projections
                .FirstOrDefaultAsync(p => p.Course == course && p.Id == id)
                ?? throw new NotFoundArgumentException($"Projection id {id} not found for the course id {courseId}");

            _context.Projections.Remove(projection);
            await _context.SaveChangesAsync();

            return projection;
        }

    public async Task DeleteAllProjections(long courseId)
        {
            await ValidateCourseAsync(courseId);
            var projections = _context.Projections.Where(p => p.Course.Id == courseId);
            _context.Projections.RemoveRange(projections);
            await _context.SaveChangesAsync();
        }

        private async Task ValidateCourseAsync(long courseId)
        {
            if (!await _context.Courses.AnyAsync(c => c.Id == courseId))
                throw new NotFoundArgumentException($"Course id {courseId} not found");
        }
    }
}
