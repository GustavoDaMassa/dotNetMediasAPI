using MediasAPI.Data;
using MediasAPI.Models;
using MediasAPI.Services.Impl;
using Microsoft.EntityFrameworkCore;

namespace MediasAPI.Tests.Services.Implementations
{
    public class SimulationImplTests
    {
        private readonly DbContextOptions<AppDbContext> _dbContextOptions;

        public SimulationImplTests()
        {
            _dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        private AppDbContext CreateContext() => new AppDbContext(_dbContextOptions);

        private async Task<(Course, Projection)> SetupScenario(AppDbContext context, List<Assessment> assessments)
        {
            var course = new Course { Id = 1 };
            var projection = new Projection { Id = 1, Course = course };
            context.Courses.Add(course);
            context.Projections.Add(projection);
            foreach (var assessment in assessments)
            {
                assessment.Projection = projection;
                context.Assessments.Add(assessment);
            }
            await context.SaveChangesAsync();
            return (course, projection);
        }

        [Fact]
        public async Task Simulate_ShouldCalculateResult_WithFixedAndVariableGrades()
        {
            // Arrange
            await using var context = CreateContext();
            var assessments = new List<Assessment>
            {
                new Assessment { Identifier = "P1", Grade = 5, Fixed = true, MaxValue = 10 },
                new Assessment { Identifier = "P2", Fixed = false, MaxValue = 10 }
            };
            var (_, projection) = await SetupScenario(context, assessments);
            var service = new SimulationImpl(context);
            var polishNotation = new List<string> { "P1", "P2", "+", "2", "/" };
            double requiredGrade = 9.0;

            // Act
            var result = service.Simulate(requiredGrade, projection, polishNotation);

            // Assert
            // (5 [fixed] + 9 [simulated]) / 2 = 7
            Assert.Equal(7.0, result);
        }

        [Fact]
        public async Task Simulate_ShouldCapRequiredGradeAtMaxValue()
        {
            // Arrange
            await using var context = CreateContext();
            var assessments = new List<Assessment>
            {
                new Assessment { Identifier = "P1", Fixed = false, MaxValue = 8 }
            };
            var (_, projection) = await SetupScenario(context, assessments);
            var service = new SimulationImpl(context);
            var polishNotation = new List<string> { "P1" };
            double requiredGrade = 9.0; // Higher than MaxValue

            // Act
            var result = service.Simulate(requiredGrade, projection, polishNotation);

            // Assert
            // Should use 8 (MaxValue) instead of 9 (requiredGrade)
            Assert.Equal(8.0, result);
        }

        [Fact]
        public async Task Simulate_ShouldHandleDivisionByZero()
        {
            // Arrange
            await using var context = CreateContext();
            var assessments = new List<Assessment>();
            var (_, projection) = await SetupScenario(context, assessments);
            var service = new SimulationImpl(context);
            var polishNotation = new List<string> { "5", "0", "/" };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => service.Simulate(0, projection, polishNotation));
        }
    }
}