
using MediasAPI.Data;
using MediasAPI.Models;
using MediasAPI.Services.Impl;
using Microsoft.EntityFrameworkCore;

namespace MediasAPI.Tests.Services.Implementations
{
    public class IdentifiersDefinitionImplTests
    {
        private readonly DbContextOptions<AppDbContext> _dbContextOptions;

        public IdentifiersDefinitionImplTests()
        {
            _dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        private AppDbContext CreateContext() => new AppDbContext(_dbContextOptions);

        [Fact]
        public void DefineIdentifiers_ShouldCreateAssessmentsFromMethodString()
        {
            // Arrange
            using var context = CreateContext();
            var course = new Course { Id = 1 };
            var projection = new Projection { Id = 1, Course = course };
            context.Courses.Add(course);
            context.Projections.Add(projection);
            context.SaveChanges();

            var service = new IdentifiersDefinitionImpl(context);
            var averageMethod = "(P1[10] + P2[8.5] + Trabalho) / 3";

            // Act
            service.DefineIdentifiers(averageMethod, projection);

            // Assert
            var assessments = context.Assessments.Where(a => a.ProjectionId == projection.Id).ToList();
            Assert.Equal(3, assessments.Count);

            var p1 = assessments.FirstOrDefault(a => a.Identifier == "P1");
            Assert.NotNull(p1);
            Assert.Equal(10, p1.MaxValue);

            var p2 = assessments.FirstOrDefault(a => a.Identifier == "P2");
            Assert.NotNull(p2);
            Assert.Equal(8.5, p2.MaxValue);

            var trabalho = assessments.FirstOrDefault(a => a.Identifier == "Trabalho");
            Assert.NotNull(trabalho);
            Assert.Equal(10, trabalho.MaxValue); // Default value
        }

        [Fact]
        public void DefineIdentifiers_ShouldNotCreateDuplicateAssessments()
        {
            // Arrange
            using var context = CreateContext();
            var course = new Course { Id = 1 };
            var projection = new Projection { Id = 1, Course = course };
            var existingAssessment = new Assessment { Identifier = "P1", Projection = projection };
            context.Courses.Add(course);
            context.Projections.Add(projection);
            context.Assessments.Add(existingAssessment);
            context.SaveChanges();

            var service = new IdentifiersDefinitionImpl(context);
            var averageMethod = "P1 + P2";

            // Act
            service.DefineIdentifiers(averageMethod, projection);

            // Assert
            var assessments = context.Assessments.Where(a => a.ProjectionId == projection.Id).ToList();
            Assert.Equal(2, assessments.Count); // P1 (existing) + P2 (new)
        }
    }
}
