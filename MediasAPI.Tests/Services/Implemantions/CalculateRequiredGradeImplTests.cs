
using MediasAPI.Data;
using MediasAPI.Models;
using MediasAPI.Services.Impl;
using MediasAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace MediasAPI.Tests.Services.Implementations
{
    public class CalculateRequiredGradeImplTests
    {
        private readonly DbContextOptions<AppDbContext> _dbContextOptions;
        private readonly Mock<IConvertToPolishNotation> _mockConvertToPolishNotation;
        private readonly Mock<ISimulationResult> _mockSimulationResult;

        public CalculateRequiredGradeImplTests()
        {
            _dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _mockConvertToPolishNotation = new Mock<IConvertToPolishNotation>();
            _mockSimulationResult = new Mock<ISimulationResult>();
        }

        private AppDbContext CreateContext() => new AppDbContext(_dbContextOptions);

        private async Task<(Course, Projection)> SetupScenario(AppDbContext context, List<Assessment> assessments)
        {
            var course = new Course { Id = 1, Name = "Test Course", AverageMethod = "(P1+P2)/2", CutOffGrade = 7 };
            var projection = new Projection { Id = 1, Name = "Test Projection", Course = course };
            context.Courses.Add(course);
            context.Projections.Add(projection);
            context.Assessments.AddRange(assessments);
            await context.SaveChangesAsync();
            return (course, projection);
        }

        [Fact]
        public async Task CalculateRequiredGrade_ShouldSetRequiredGradeToPass()
        {
            // Arrange
            await using var context = CreateContext();
            var assessments = new List<Assessment>
            {
                new Assessment { Identifier = "P1", MaxValue = 10, Fixed = true, Grade = 5, ProjectionId = 1 },
                new Assessment { Identifier = "P2", MaxValue = 10, Fixed = false, ProjectionId = 1 }
            };
            var (course, projection) = await SetupScenario(context, assessments);
            var polishNotation = new List<string> { "P1", "P2", "+", "2", "/" };

            _mockConvertToPolishNotation.Setup(c => c.ConvertToPolishNotation(course.AverageMethod)).Returns(polishNotation);

            // Simulate that a grade of 9 is needed on P2 to reach the cutoff of 7
            _mockSimulationResult.Setup(s => s.Simulate(It.Is<double>(d => d < 9.0), projection, polishNotation)).Returns(6.9);
            _mockSimulationResult.Setup(s => s.Simulate(It.Is<double>(d => d >= 9.0), projection, polishNotation)).Returns(7.0);

            var service = new CalculateRequiredGradeImpl(context, _mockConvertToPolishNotation.Object, _mockSimulationResult.Object);

            // Act
            await service.CalculateRequiredGrade(projection, course);

            // Assert
            var p2Assessment = await context.Assessments.FirstAsync(a => a.Identifier == "P2");
            Assert.Equal(9.0, p2Assessment.RequiredGrade, 1);
        }

        [Fact]
        public async Task CalculateRequiredGrade_ShouldSetRequiredGradeToMaxValue_WhenPassIsImpossible()
        {
            // Arrange
            await using var context = CreateContext();
            var assessments = new List<Assessment>
            {
                new Assessment { Identifier = "P1", MaxValue = 10, Fixed = true, Grade = 2, ProjectionId = 1 },
                new Assessment { Identifier = "P2", MaxValue = 10, Fixed = false, ProjectionId = 1 }
            };
            var (course, projection) = await SetupScenario(context, assessments);
            var polishNotation = new List<string> { "P1", "P2", "+", "2", "/" };

            _mockConvertToPolishNotation.Setup(c => c.ConvertToPolishNotation(course.AverageMethod)).Returns(polishNotation);

            // Simulate that even with a max grade on P2, the cutoff is not reached
            _mockSimulationResult.Setup(s => s.Simulate(It.IsAny<double>(), projection, polishNotation)).Returns(6.0); // (2 + 10) / 2 = 6 < 7

            var service = new CalculateRequiredGradeImpl(context, _mockConvertToPolishNotation.Object, _mockSimulationResult.Object);

            // Act
            await service.CalculateRequiredGrade(projection, course);

            // Assert
            var p2Assessment = await context.Assessments.FirstAsync(a => a.Identifier == "P2");
            Assert.Equal(10.0, p2Assessment.RequiredGrade);
        }

        [Fact]
        public async Task CalculateRequiredGrade_ShouldSetRequiredGradeToZero_WhenAlreadyPassed()
        {
            // Arrange
            await using var context = CreateContext();
            var assessments = new List<Assessment>
            {
                new Assessment { Identifier = "P1", MaxValue = 10, Fixed = true, Grade = 10, ProjectionId = 1 },
                new Assessment { Identifier = "P2", MaxValue = 10, Fixed = false, ProjectionId = 1 }
            };
            var (course, projection) = await SetupScenario(context, assessments);
            var polishNotation = new List<string> { "P1", "P2", "+", "2", "/" };

            _mockConvertToPolishNotation.Setup(c => c.ConvertToPolishNotation(course.AverageMethod)).Returns(polishNotation);

            // Simulate that even with 0 on P2, the grade is above cutoff
            _mockSimulationResult.Setup(s => s.Simulate(0, projection, polishNotation)).Returns(7.5); // (10 + 5) / 2 = 7.5 > 7
            _mockSimulationResult.Setup(s => s.Simulate(It.Is<double>(d => d > 0), projection, polishNotation)).Returns(8.0);

            var service = new CalculateRequiredGradeImpl(context, _mockConvertToPolishNotation.Object, _mockSimulationResult.Object);

            // Act
            await service.CalculateRequiredGrade(projection, course);

            // Assert
            var p2Assessment = await context.Assessments.FirstAsync(a => a.Identifier == "P2");
            Assert.Equal(0, p2Assessment.RequiredGrade);
        }
    }
}
