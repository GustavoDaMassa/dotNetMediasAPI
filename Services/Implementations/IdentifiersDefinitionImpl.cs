using System;
using System.Linq;
using System.Text.RegularExpressions;
using MediasAPI.Data;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;

namespace MediasAPI.Services.Impl
{
    public class IdentifiersDefinitionImpl : IIdentifiersDefinition
    {
        private readonly AppDbContext _dbContext;

        public IdentifiersDefinitionImpl(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void DefineIdentifiers(string averageMethod, Projection projection)
        {
            string identifierRegex = @"(?<!@)\w*[A-Za-z]\w*(\[(\d+(([.,])?\d+)?)])?";
            var pattern = new Regex(identifierRegex);
            var cleanedMethod = averageMethod.Replace(" ", "");
            var matches = pattern.Matches(cleanedMethod);

            foreach (Match match in matches)
            {
                string identifierOnly = Regex.Replace(match.Value, @"(\[(\d+(([.,])?\d+)?)])?", "");

                // Ignora se já existe no banco
                if (_dbContext.Assessments.Any(a => a.ProjectionId == projection.Id && a.Identifier == identifierOnly))
                    continue;

                var assessment = new Assessment
                {
                    Identifier = identifierOnly,
                    ProjectionId = projection.Id
                };

                var maxValueMatch = Regex.Match(match.Value, @"(?<=\[)(\d+(([.,])?\d+)?)");
                if (maxValueMatch.Success)
                    assessment.MaxValue = double.Parse(maxValueMatch.Value.Replace(",", "."));

                _dbContext.Assessments.Add(assessment);
                _dbContext.SaveChanges();

                projection.Assessments.Add(assessment);
            }
        }
    }
}
