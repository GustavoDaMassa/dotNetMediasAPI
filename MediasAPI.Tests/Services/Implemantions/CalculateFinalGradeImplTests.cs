
using MediasAPI.Data;
using MediasAPI.Models;
using MediasAPI.Services.Impl;
using MediasAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace MediasAPI.Tests.Services.Implementations
{
    public class CalculateFinalGradeImplTests
    {
        private readonly DbContextOptions<AppDbContext> _dbContextOptions;
        private readonly Mock<IConvertToPolishNotation> _mockConvertToPolishNotation;

        public CalculateFinalGradeImplTests()
        {
            _dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _mockConvertToPolishNotation = new Mock<IConvertToPolishNotation>();
        }

        private AppDbContext CreateContext() => new AppDbContext(_dbContextOptions);

        private async Task<(Course, Projection)> SetupScenario(AppDbContext context, Dictionary<string, double> assessmentGrades)
        {
            var course = new Course { Id = 1, Name = "Test Course", AverageMethod = "", CutOffGrade = 5 };
            var projection = new Projection { Id = 1, Name = "Test Projection", Course = course };
            context.Courses.Add(course);
            context.Projections.Add(projection);

            foreach (var item in assessmentGrades)
            {
                var assessment = new Assessment
                {
                    Identifier = item.Key,
                    Grade = item.Value,
                    Projection = projection
                };
                context.Assessments.Add(assessment);
            }
            await context.SaveChangesAsync();
            return (course, projection);
        }

        [Theory]
        [InlineData("P1 P2 +", new[] { "P1", "P2", "+" }, 15.0)] // 7 + 8
        [InlineData("P1 P2 -", new[] { "P1", "P2", "-" }, -1.0)] // 7 - 8
        [InlineData("P1 P2 *", new[] { "P1", "P2", "*" }, 56.0)] // 7 * 8
        [InlineData("P2 P1 /", new[] { "P2", "P1", "/" }, 1.14, 2)] // 8 / 7
        [InlineData("P1 0.4 * P2 0.6 * +", new[] { "P1", "0.4", "*", "P2", "0.6", "*", "+" }, 7.6)] // (7 * 0.4) + (8 * 0.6)
        public async Task CalculateResult_ShouldComputeCorrectly_ForBasicArithmetic(string averageMethod, string[] polishNotation, double expected, int precision = 1)
        {
            // Arrange
            await using var context = CreateContext();
            var assessmentGrades = new Dictionary<string, double> { { "P1", 7.0 }, { "P2", 8.0 } };
            var (course, projection) = await SetupScenario(context, assessmentGrades);
            course.AverageMethod = averageMethod;

            _mockConvertToPolishNotation.Setup(c => c.ConvertToPolishNotation(averageMethod)).Returns(polishNotation.ToList());

            var service = new CalculateFinalGradeImpl(context, _mockConvertToPolishNotation.Object);

            // Act
            service.CalculateResult(projection, course.AverageMethod);

            // Assert
            var resultProjection = await context.Projections.FindAsync(projection.Id);
            Assert.NotNull(resultProjection);
            Assert.Equal(expected, resultProjection.FinalGrade, precision);
        }

        [Fact]
        public async Task CalculateResult_ShouldComputeCorrectly_ForMaxFunction()
        {
            // Arrange
            await using var context = CreateContext();
            var assessmentGrades = new Dictionary<string, double> { { "P1", 7.0 }, { "P2", 8.0 }, { "P3", 5.0 } };
            var (course, projection) = await SetupScenario(context, assessmentGrades);
            var averageMethod = "(P1, P2, P3) @M[2]"; // Soma as 2 maiores notas
            var polishNotation = new List<string> { "P1", "P2", "P3", "@M[2]" };

            _mockConvertToPolishNotation.Setup(c => c.ConvertToPolishNotation(averageMethod)).Returns(polishNotation);

            var service = new CalculateFinalGradeImpl(context, _mockConvertToPolishNotation.Object);

            // Act
            service.CalculateResult(projection, course.AverageMethod);

            // Assert
            var resultProjection = await context.Projections.FindAsync(projection.Id);
            Assert.NotNull(resultProjection);
            Assert.Equal(15.0, resultProjection.FinalGrade); // 8.0 (P2) + 7.0 (P1)
        }

        [Fact]
        public async Task CalculateResult_ShouldThrowArgumentException_ForInvalidOperator()
        {
            // Arrange
            await using var context = CreateContext();
            var assessmentGrades = new Dictionary<string, double> { { "P1", 7.0 }, { "P2", 8.0 } };
            var (course, projection) = await SetupScenario(context, assessmentGrades);
            var averageMethod = "P1 P2 ^"; // Invalid operator
            var polishNotation = new List<string> { "P1", "P2", "^" };

            _mockConvertToPolishNotation.Setup(c => c.ConvertToPolishNotation(averageMethod)).Returns(polishNotation);

            var service = new CalculateFinalGradeImpl(context, _mockConvertToPolishNotation.Object);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => service.CalculateResult(projection, course.AverageMethod));
        }
    }
}
