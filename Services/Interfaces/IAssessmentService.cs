using System.Collections.Generic;
using MediasAPI.Models;
using MediasAPI.Dtos;

namespace MediasAPI.Services.Interfaces
{
    public interface IAssessmentService
    {
    Task CreateAssessment(Projection projectionId);

        Task<List<Assessment>> ListAssessment(long projectionId);

        Task<Assessment> InsertGrade(long projectionId, long id, DoubleRequestDTO gradeDto);
    }
}
