using MediasAPI.Data;
using MediasAPI.Dtos;
using MediasAPI.Exceptions;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediasAPI.Services.Impl
{
    public class CourseServiceImpl : ICourseService
    {
    private readonly IProjectionService _projectionService;
        private readonly AppDbContext _context;

    public CourseServiceImpl(IProjectionService projectionService, AppDbContext context)
        {
            _projectionService = projectionService;
            _context = context;
        }

        public async Task<Course> CreateCourse(long userId, RequestCourseDTO courseDto)
        {
            await ValidateUserAsync(userId);
            var user = await _context.Users.FindAsync(userId);

            if (await _context.Courses.AnyAsync(c => c.User == user && c.Name == courseDto.Name))
                throw new DataIntegrityException(courseDto.Name);

            var course = new Course
            {
                User = user,
                Name = courseDto.Name,
                AverageMethod = courseDto.AverageMethod,
                CutOffGrade = courseDto.CutOffGrade
            };

            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();

            await _projectionService.CreateProjection(course.Id, new StringRequestDTO { String = course.Name });

            return course;
        }

        
        public async Task<IEnumerable<Course>> ListCourses(long userId)
        {
            await ValidateUserAsync(userId);
            var user = await _context.Users.FindAsync(userId);
            return await _context.Courses.Where(c => c.User == user).ToListAsync();
        }

        public async Task<Course> UpdateCourseName(long userId, long id, StringRequestDTO nameDto)
        {
            await ValidateUserAsync(userId);
            var user = await _context.Users.FindAsync(userId);

            if (await _context.Courses.AnyAsync(c => c.User == user && c.Name == nameDto.String))
                throw new DataIntegrityException(nameDto.String);

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.User == user && c.Id == id)
                ?? throw new NotFoundArgumentException($"Course id {id} not found for UserId {userId}");

            course.Name = nameDto.String;
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();

            return course;
        }

        public async Task<Course> UpdateCourseAverageMethod(long userId, long id, StringRequestDTO averageMethodDto)
        {
            await ValidateUserAsync(userId);
            var user = await _context.Users.FindAsync(userId);

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.User == user && c.Id == id)
                ?? throw new NotFoundArgumentException($"Course id {id} not found for UserId {userId}");

            await _projectionService.DeleteAllProjections(course.Id);

            course.AverageMethod = averageMethodDto.String;
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();

            await _projectionService.CreateProjection(course.Id, new StringRequestDTO { String = course.Name });

            return course;
        }

        public async Task<Course> UpdateCourseCutOffGrade(long userId, long id, DoubleRequestDTO cutOffGradeDto)
        {
            await ValidateUserAsync(userId);
            var user = await _context.Users.FindAsync(userId);

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.User == user && c.Id == id)
                ?? throw new NotFoundArgumentException($"Course id {id} not found for UserId {userId}");

            course.CutOffGrade = cutOffGradeDto.Value;
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();

            return course;
        }

        public async Task<Course> DeleteCourse(long userId, long id)
        {
            await ValidateUserAsync(userId);
            var user = await _context.Users.FindAsync(userId);

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.User == user && c.Id == id)
                ?? throw new NotFoundArgumentException($"Course id {id} not found for UserId {userId}");

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return course;
        }

        private async Task ValidateUserAsync(long userId)
        {
            if (!await _context.Users.AnyAsync(u => u.Id == userId))
                throw new NotFoundArgumentException($"User id {userId} not found");
        }
    }
}
