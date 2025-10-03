using MediasAPI.Data;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace MediasAPI.Services.Impl
{
    public class CalculateRequiredGradeImpl : ICalculateRequiredGrade
    {
        private readonly AppDbContext _context;
        private readonly IConvertToPolishNotation _convertToPolishNotation;
        private readonly ISimulationResult _simulationResult;

        public CalculateRequiredGradeImpl(
            AppDbContext context,
            IConvertToPolishNotation convertToPolishNotation,
            ISimulationResult simulationResult)
        {
            _context = context;
            _convertToPolishNotation = convertToPolishNotation;
            _simulationResult = simulationResult;
        }

    public async Task CalculateRequiredGrade(Projection projection, Course course)
        {
            var polishNotation = _convertToPolishNotation.ConvertToPolishNotation(course.AverageMethod);

            double biggerMaxValue = await _context.Assessments
                .Where(a => a.Projection.Id == projection.Id)
                .MaxAsync(a => a.MaxValue);

            double cutOffGrade = course.CutOffGrade;
            double requiredGrade = 0;
            double result = 0;

            // Passo principal de iteração para encontrar a nota necessária
            for (int i = 0; i <= biggerMaxValue * 100; i += 100)
            {
                requiredGrade = (double)i / 100;
                result = _simulationResult.Simulate(requiredGrade, projection, polishNotation);
                if (result >= cutOffGrade) break;
            }

            // Ajustes finos caso ultrapasse ou não atinja o cutOffGrade
            if (result > cutOffGrade)
            {
                int j;
                for (j = (int)(requiredGrade * 100) - 10; j >= (int)(requiredGrade * 100) - 100; j -= 10)
                {
                    if (j <= 0)
                    {
                        requiredGrade = 0;
                        break;
                    }
                    requiredGrade = (double)j / 100;
                    result = _simulationResult.Simulate(requiredGrade, projection, polishNotation);
                    if (result <= cutOffGrade) break;
                }

                if (result < cutOffGrade)
                {
                    for (int k = j + 10; k <= j + 10; k++)
                    {
                        requiredGrade = (double)k / 100;
                        result = _simulationResult.Simulate(requiredGrade, projection, polishNotation);
                        if (result >= cutOffGrade) break;
                    }
                }
            }

            if (result < cutOffGrade)
            {
                foreach (var token in polishNotation)
                {
                    if (Regex.IsMatch(token, @"\w*[A-Za-z]\w*(\[(\d+([.,]?\d+)?)])?"))
                    {
                        string identifier = Regex.Replace(token, @"(\[(\d+([.,]?\d+)?)])?", "");
                        var assessment = await _context.Assessments
                            .FirstOrDefaultAsync(a => a.Projection.Id == projection.Id && a.Identifier == identifier);

                        if (!assessment.Fixed)
                            assessment.RequiredGrade = assessment.MaxValue;
                        else
                            assessment.RequiredGrade = 0.0;

                        _context.Assessments.Update(assessment);
                        await _context.SaveChangesAsync();
                    }
                }
            }
            else
            {
                foreach (var token in polishNotation)
                {
                    if (Regex.IsMatch(token, @"\w*[A-Za-z]\w*(\[(\d+([.,]?\d+)?)])?"))
                    {
                        string identifier = Regex.Replace(token, @"(\[(\d+([.,]?\d+)?)])?", "");
                        var assessment = await _context.Assessments
                            .FirstOrDefaultAsync(a => a.Projection.Id == projection.Id && a.Identifier == identifier);

                        if (!assessment.Fixed)
                            assessment.RequiredGrade = Math.Min(requiredGrade, assessment.MaxValue);
                        else
                            assessment.RequiredGrade = 0.0;

                        _context.Assessments.Update(assessment);
                        await _context.SaveChangesAsync();
                    }
                }
            }
        }
    }
}
