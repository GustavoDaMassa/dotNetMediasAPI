using MediasAPI.Data;
using MediasAPI.Dtos;
using MediasAPI.Exceptions;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediasAPI.Services.Impl
{
    public class AssessmentServiceImpl : IAssessmentService
    {
        private readonly AppDbContext _context;
        private readonly IIdentifiersDefinition _identifiersDefinition;
        private readonly ICalculateFinalGrade _calculateFinalGrade;
        private readonly ICalculateRequiredGrade _calculateRequiredGrade;

        public AssessmentServiceImpl(
            AppDbContext context,
            IIdentifiersDefinition identifiersDefinition,
            ICalculateFinalGrade calculateFinalGrade,
            ICalculateRequiredGrade calculateRequiredGrade)
        {
            _context = context;
            _identifiersDefinition = identifiersDefinition;
            _calculateFinalGrade = calculateFinalGrade;
            _calculateRequiredGrade = calculateRequiredGrade;
        }

    public async Task CreateAssessment(Projection projection)
        {
            var course = projection.Course;
            _identifiersDefinition.DefineIdentifiers(course.AverageMethod, projection);
            _calculateFinalGrade.CalculateResult(projection, course.AverageMethod);
            await _calculateRequiredGrade.CalculateRequiredGrade(projection, course);

            await Task.CompletedTask; // Mantendo a assinatura assíncrona
        }

        public async Task<List<Assessment>> ListAssessment(long projectionId)
        {
            await ValidateProjection(projectionId);

            var projection = await _context.Projections.FindAsync(projectionId)
                             ?? throw new NotFoundArgumentException($"Projection id {projectionId} not found");

            return await _context.Assessments
                .Where(a => a.Projection == projection)
                .ToListAsync();
        }

        public async Task<Assessment> InsertGrade(long projectionId, long id, DoubleRequestDTO gradeDto)
        {
            await ValidateProjection(projectionId);

            var projection = await _context.Projections.FindAsync(projectionId)
                             ?? throw new NotFoundArgumentException($"Projection id {projectionId} not found");

            var assessment = await _context.Assessments
                .FirstOrDefaultAsync(a => a.Projection.Id == projectionId && a.Id == id)
                ?? throw new NotFoundArgumentException($"Assessment id {id} not found for the Projection id {projectionId}");

            var course = assessment.Projection.Course;

            if (gradeDto.Value <= assessment.MaxValue)
                assessment.Grade = gradeDto.Value;
            else
                throw new ArgumentException($"It is not allowed to enter a grade higher than {assessment.MaxValue}");

            assessment.Fixed = true;

            _calculateFinalGrade.CalculateResult(projection, course.AverageMethod);
            await _calculateRequiredGrade.CalculateRequiredGrade(projection, course);

            _context.Assessments.Update(assessment);
            await _context.SaveChangesAsync();

            return assessment;
        }

        private async Task ValidateProjection(long projectionId)
        {
            if (!await _context.Projections.AnyAsync(p => p.Id == projectionId))
                throw new NotFoundArgumentException($"Projection Id {projectionId} not found");
        }

       
    }
}
