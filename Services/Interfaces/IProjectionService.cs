using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MediasAPI.Models;
using MediasAPI.Dtos;

namespace MediasAPI.Services.Interfaces
{
    public interface IProjectionService
    {
        Task<Projection> CreateProjection(long courseId, [Required] StringRequestDTO projectionName);

        Task<List<Projection>> ListProjection(long courseId);

        Task<Projection> UpdateProjectionName(long courseId, long id, StringRequestDTO newProjectionName);

        Task<Projection> DeleteProjection(long courseId, long id);

        Task DeleteAllProjections(long courseId);
    }
}
