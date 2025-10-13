
using MediasAPI.Data;
using MediasAPI.Dtos;
using MediasAPI.Exceptions;
using MediasAPI.Models;
using MediasAPI.Services.Impl;
using MediasAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace MediasAPI.Tests.Services.Implementations
{
    public class CourseServiceImplTests
    {
        private readonly DbContextOptions<AppDbContext> _dbContextOptions;
        private readonly Mock<IProjectionService> _mockProjectionService;

        public CourseServiceImplTests()
        {
            _dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _mockProjectionService = new Mock<IProjectionService>();
        }

        private AppDbContext CreateContext() => new AppDbContext(_dbContextOptions);

        private async Task<User> CreateTestUser(AppDbContext context)
        {
            var user = new User { Id = 1, Name = "Test User", Email = "user@test.com", PasswordHash = "p" };
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        [Fact]
        public async Task CreateCourse_ShouldCreateCourse_WhenDataIsValid()
        {
            // Arrange
            await using var context = CreateContext();
            var user = await CreateTestUser(context);
            var service = new CourseServiceImpl(_mockProjectionService.Object, context);
            var courseDto = new RequestCourseDTO { Name = "Math", AverageMethod = "(P1+P2)/2", CutOffGrade = 7 };

            // Act
            var result = await service.CreateCourse(user.Id, courseDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(courseDto.Name, result.Name);
            Assert.Equal(user.Id, result.User.Id);
            _mockProjectionService.Verify(p => p.CreateProjection(result.Id, It.IsAny<StringRequestDTO>()), Times.Once);
        }

        [Fact]
        public async Task CreateCourse_ShouldThrowNotFoundArgumentException_WhenUserDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();
            var service = new CourseServiceImpl(_mockProjectionService.Object, context);
            var courseDto = new RequestCourseDTO { Name = "Math" };

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundArgumentException>(() => service.CreateCourse(99, courseDto));
        }

        [Fact]
        public async Task CreateCourse_ShouldThrowDataIntegrityException_WhenCourseNameExistsForUser()
        {
            // Arrange
            await using var context = CreateContext();
            var user = await CreateTestUser(context);
            var existingCourse = new Course { Name = "Math", User = user, AverageMethod = "m", CutOffGrade = 5 };
            context.Courses.Add(existingCourse);
            await context.SaveChangesAsync();

            var service = new CourseServiceImpl(_mockProjectionService.Object, context);
            var courseDto = new RequestCourseDTO { Name = "Math" };

            // Act & Assert
            await Assert.ThrowsAsync<DataIntegrityException>(() => service.CreateCourse(user.Id, courseDto));
        }

        [Fact]
        public async Task ListCourses_ShouldReturnUserCourses_WhenUserExists()
        {
            // Arrange
            await using var context = CreateContext();
            var user = await CreateTestUser(context);
            context.Courses.AddRange(
                new Course { Name = "Math", User = user, AverageMethod = "m", CutOffGrade = 5 },
                new Course { Name = "Science", User = user, AverageMethod = "m", CutOffGrade = 5 }
            );
            await context.SaveChangesAsync();
            var service = new CourseServiceImpl(_mockProjectionService.Object, context);

            // Act
            var result = await service.ListCourses(user.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task UpdateCourseName_ShouldUpdateName_WhenCourseExists()
        {
            // Arrange
            await using var context = CreateContext();
            var user = await CreateTestUser(context);
            var course = new Course { Id = 1, Name = "Old Name", User = user, AverageMethod = "m", CutOffGrade = 5 };
            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var service = new CourseServiceImpl(_mockProjectionService.Object, context);
            var nameDto = new StringRequestDTO { String = "New Name" };

            // Act
            var result = await service.UpdateCourseName(user.Id, course.Id, nameDto);

            // Assert
            Assert.Equal("New Name", result.Name);
        }

        [Fact]
        public async Task UpdateCourseName_ShouldThrowNotFoundArgumentException_WhenCourseDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();
            var user = await CreateTestUser(context);
            var service = new CourseServiceImpl(_mockProjectionService.Object, context);
            var nameDto = new StringRequestDTO { String = "New Name" };

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundArgumentException>(() => service.UpdateCourseName(user.Id, 99, nameDto));
        }

        [Fact]
        public async Task DeleteCourse_ShouldRemoveCourse_WhenCourseExists()
        {
            // Arrange
            await using var context = CreateContext();
            var user = await CreateTestUser(context);
            var course = new Course { Id = 1, Name = "To Delete", User = user, AverageMethod = "m", CutOffGrade = 5 };
            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var service = new CourseServiceImpl(_mockProjectionService.Object, context);

            // Act
            await service.DeleteCourse(user.Id, course.Id);

            // Assert
            var courseInDb = await context.Courses.FindAsync(course.Id);
            Assert.Null(courseInDb);
        }
    }
}
