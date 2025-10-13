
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
    public class AssessmentServiceImplTests
    {
        private readonly DbContextOptions<AppDbContext> _dbContextOptions;
        private readonly Mock<IIdentifiersDefinition> _mockIdentifiersDefinition;
        private readonly Mock<ICalculateFinalGrade> _mockCalculateFinalGrade;
        private readonly Mock<ICalculateRequiredGrade> _mockCalculateRequiredGrade;

        public AssessmentServiceImplTests()
        {
            _dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _mockIdentifiersDefinition = new Mock<IIdentifiersDefinition>();
            _mockCalculateFinalGrade = new Mock<ICalculateFinalGrade>();
            _mockCalculateRequiredGrade = new Mock<ICalculateRequiredGrade>();
        }

        private AppDbContext CreateContext() => new AppDbContext(_dbContextOptions);

        private async Task<(User, Course, Projection)> CreateFullTestScenario(AppDbContext context)
        {
            var user = new User { Id = 1, Name = "Test User", Email = "user@test.com", PasswordHash = "p" };
            var course = new Course { Id = 1, Name = "Math", AverageMethod = "(P1+P2)/2", CutOffGrade = 7, User = user };
            var projection = new Projection { Id = 1, Name = "Test Projection", Course = course };
            context.Users.Add(user);
            context.Courses.Add(course);
            context.Projections.Add(projection);
            await context.SaveChangesAsync();
            return (user, course, projection);
        }

        [Fact]
        public async Task CreateAssessment_ShouldCallDependenciesAndComplete()
        {
            // Arrange
            await using var context = CreateContext();
            var (_, course, projection) = await CreateFullTestScenario(context);
            var service = new AssessmentServiceImpl(context, _mockIdentifiersDefinition.Object, _mockCalculateFinalGrade.Object, _mockCalculateRequiredGrade.Object);

            // Act
            await service.CreateAssessment(projection);

            // Assert
            _mockIdentifiersDefinition.Verify(i => i.DefineIdentifiers(course.AverageMethod, projection), Times.Once);
            _mockCalculateFinalGrade.Verify(c => c.CalculateResult(projection, course.AverageMethod), Times.Once);
            _mockCalculateRequiredGrade.Verify(c => c.CalculateRequiredGrade(projection, course), Times.Once);
        }

        [Fact]
        public async Task ListAssessment_ShouldReturnAssessmentsForProjection()
        {
            // Arrange
            await using var context = CreateContext();
            var (_, _, projection) = await CreateFullTestScenario(context);
            var assessment1 = new Assessment { Id = 1, Name = "P1", MaxValue = 10, Projection = projection };
            var assessment2 = new Assessment { Id = 2, Name = "P2", MaxValue = 10, Projection = projection };
            context.Assessments.AddRange(assessment1, assessment2);
            await context.SaveChangesAsync();

            var service = new AssessmentServiceImpl(context, _mockIdentifiersDefinition.Object, _mockCalculateFinalGrade.Object, _mockCalculateRequiredGrade.Object);

            // Act
            var result = await service.ListAssessment(projection.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task ListAssessment_ShouldThrowNotFoundArgumentException_WhenProjectionDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();
            var service = new AssessmentServiceImpl(context, _mockIdentifiersDefinition.Object, _mockCalculateFinalGrade.Object, _mockCalculateRequiredGrade.Object);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundArgumentException>(() => service.ListAssessment(99));
        }

        [Fact]
        public async Task InsertGrade_ShouldUpdateGradeAndFixAssessment()
        {
            // Arrange
            await using var context = CreateContext();
            var (_, course, projection) = await CreateFullTestScenario(context);
            var assessment = new Assessment { Id = 1, Name = "P1", MaxValue = 10, Projection = projection, Fixed = false };
            context.Assessments.Add(assessment);
            await context.SaveChangesAsync();

            var service = new AssessmentServiceImpl(context, _mockIdentifiersDefinition.Object, _mockCalculateFinalGrade.Object, _mockCalculateRequiredGrade.Object);
            var gradeDto = new DoubleRequestDTO { Value = 8.5 };

            // Act
            var result = await service.InsertGrade(projection.Id, assessment.Id, gradeDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(8.5, result.Grade);
            Assert.True(result.Fixed);
            _mockCalculateFinalGrade.Verify(c => c.CalculateResult(projection, course.AverageMethod), Times.Once);
            _mockCalculateRequiredGrade.Verify(c => c.CalculateRequiredGrade(projection, course), Times.Once);
        }

        [Fact]
        public async Task InsertGrade_ShouldThrowArgumentException_WhenGradeIsHigherThanMaxValue()
        {
            // Arrange
            await using var context = CreateContext();
            var (_, _, projection) = await CreateFullTestScenario(context);
            var assessment = new Assessment { Id = 1, Name = "P1", MaxValue = 10, Projection = projection };
            context.Assessments.Add(assessment);
            await context.SaveChangesAsync();

            var service = new AssessmentServiceImpl(context, _mockIdentifiersDefinition.Object, _mockCalculateFinalGrade.Object, _mockCalculateRequiredGrade.Object);
            var gradeDto = new DoubleRequestDTO { Value = 11 };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.InsertGrade(projection.Id, assessment.Id, gradeDto));
        }

        [Fact]
        public async Task InsertGrade_ShouldThrowNotFoundArgumentException_WhenAssessmentDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();
            var (_, _, projection) = await CreateFullTestScenario(context);
            var service = new AssessmentServiceImpl(context, _mockIdentifiersDefinition.Object, _mockCalculateFinalGrade.Object, _mockCalculateRequiredGrade.Object);
            var gradeDto = new DoubleRequestDTO { Value = 8 };

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundArgumentException>(() => service.InsertGrade(projection.Id, 99, gradeDto));
        }
    }
}
