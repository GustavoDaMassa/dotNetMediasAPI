using MediasAPI.Dtos;
using MediasAPI.Models;
using System.Collections.Generic;

namespace MediasAPI.Services.Interfaces
{
    public interface ICourseService
    {
        Task<Course> CreateCourse(long userId, RequestCourseDTO course);

        Task<IEnumerable<Course>> ListCourses(long userId);

        Task<Course> UpdateCourseName(long userId, long id, StringRequestDTO nameDto);

        Task<Course> UpdateCourseAverageMethod(long userId, long id, StringRequestDTO averageMethodDto);

        Task<Course> UpdateCourseCutOffGrade(long userId, long id, DoubleRequestDTO cutOffGradeDto);

        Task<Course> DeleteCourse(long userId, long id);
    }
}
