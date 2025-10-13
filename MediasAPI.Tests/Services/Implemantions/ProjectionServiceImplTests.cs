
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
    public class ProjectionServiceImplTests
    {
        private readonly DbContextOptions<AppDbContext> _dbContextOptions;
        private readonly Mock<IAssessmentService> _mockAssessmentService;

        public ProjectionServiceImplTests()
        {
            _dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _mockAssessmentService = new Mock<IAssessmentService>();
        }

        private AppDbContext CreateContext() => new AppDbContext(_dbContextOptions);

        private async Task<Course> CreateTestCourse(AppDbContext context)
        {
            var user = new User { Id = 1, Name = "Test User", Email = "user@test.com", PasswordHash = "p" };
            var course = new Course { Id = 1, Name = "Math", User = user };
            context.Users.Add(user);
            context.Courses.Add(course);
            await context.SaveChangesAsync();
            return course;
        }

        [Fact]
        public async Task CreateProjection_ShouldCreateProjectionAndCallAssessmentService()
        {
            // Arrange
            await using var context = CreateContext();
            var course = await CreateTestCourse(context);
            var service = new ProjectionServiceImpl(_mockAssessmentService.Object, context);
            var projectionName = new StringRequestDTO { String = "Finals" };

            // Act
            var result = await service.CreateProjection(course.Id, projectionName);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(projectionName.String, result.Name);
            _mockAssessmentService.Verify(a => a.CreateAssessment(result), Times.Once);
        }

        [Fact]
        public async Task CreateProjection_ShouldThrowDataIntegrityException_WhenNameExists()
        {
            // Arrange
            await using var context = CreateContext();
            var course = await CreateTestCourse(context);
            var existingProjection = new Projection { Name = "Finals", Course = course };
            context.Projections.Add(existingProjection);
            await context.SaveChangesAsync();

            var service = new ProjectionServiceImpl(_mockAssessmentService.Object, context);
            var projectionName = new StringRequestDTO { String = "Finals" };

            // Act & Assert
            await Assert.ThrowsAsync<DataIntegrityException>(() => service.CreateProjection(course.Id, projectionName));
        }

        [Fact]
        public async Task ListProjection_ShouldReturnProjectionsForCourse()
        {
            // Arrange
            await using var context = CreateContext();
            var course = await CreateTestCourse(context);
            context.Projections.AddRange(
                new Projection { Name = "P1", Course = course },
                new Projection { Name = "P2", Course = course }
            );
            await context.SaveChangesAsync();
            var service = new ProjectionServiceImpl(_mockAssessmentService.Object, context);

            // Act
            var result = await service.ListProjection(course.Id);

            // Assert
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task DeleteProjection_ShouldRemoveProjection()
        {
            // Arrange
            await using var context = CreateContext();
            var course = await CreateTestCourse(context);
            var projection = new Projection { Id = 1, Name = "ToDelete", Course = course };
            context.Projections.Add(projection);
            await context.SaveChangesAsync();

            var service = new ProjectionServiceImpl(_mockAssessmentService.Object, context);

            // Act
            await service.DeleteProjection(course.Id, projection.Id);

            // Assert
            var projectionInDb = await context.Projections.FindAsync(projection.Id);
            Assert.Null(projectionInDb);
        }

        [Fact]
        public async Task DeleteAllProjections_ShouldRemoveAllProjectionsForCourse()
        {
            // Arrange
            await using var context = CreateContext();
            var course = await CreateTestCourse(context);
            context.Projections.AddRange(
                new Projection { Name = "P1", Course = course },
                new Projection { Name = "P2", Course = course }
            );
            await context.SaveChangesAsync();

            var service = new ProjectionServiceImpl(_mockAssessmentService.Object, context);

            // Act
            await service.DeleteAllProjections(course.Id);

            // Assert
            var count = await context.Projections.CountAsync(p => p.Course.Id == course.Id);
            Assert.Equal(0, count);
        }
    }
}
