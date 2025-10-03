using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MediasAPI.Data;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;

namespace MediasAPI.Services.Impl
{
    public class CalculateFinalGradeImpl : ICalculateFinalGrade
    {
        private readonly AppDbContext _context;
        private readonly IConvertToPolishNotation _convertToPolishNotation;

        public CalculateFinalGradeImpl(AppDbContext context, IConvertToPolishNotation convertToPolishNotation)
        {
            _context = context;
            _convertToPolishNotation = convertToPolishNotation;
        }

        public void CalculateResult(Projection projection, string averageMethod)
        {
            List<string> polishNotation = _convertToPolishNotation.ConvertToPolishNotation(averageMethod);
            Stack<double> stackDouble = new Stack<double>();
            List<double> values = new List<double>();

            foreach (var token in polishNotation)
            {
                if (Regex.IsMatch(token, @"(\d+([.,]?\d+)?)"))
                {
                    stackDouble.Push(double.Parse(token.Replace(",", ".")));
                }
                else if (Regex.IsMatch(token, @"\w*[A-Za-z]\w*(\[(\d+([.,]?\d+)?)])?"))
                {
                    var assessment = _context.Assessments
                        .First(a => a.Identifier == Regex.Replace(token, @"(\[(\d+([.,]?\d+)?)])?", "") 
                                    && a.ProjectionId == projection.Id);
                    stackDouble.Push(assessment.Grade);
                }
                else
                {
                    if (Regex.IsMatch(token, @"[+*\-/]"))
                    {
                        double b = stackDouble.Pop();
                        double a = stackDouble.Pop();
                        stackDouble.Push(token switch
                        {
                            "+" => a + b,
                            "-" => a - b,
                            "*" => a * b,
                            "/" => a / b,
                            _ => throw new ArgumentException("Invalid operator")
                        });
                    }
                    else if (Regex.IsMatch(token, @"@M(\[\d+])?"))
                    {
                        double result = 0;
                        values.Add(stackDouble.Pop());

                        int maxValueInt = 1;
                        var maxValueMatch = Regex.Match(token.Replace(" ", ""), @"(?<=\[)\d+");
                        if (maxValueMatch.Success) maxValueInt = int.Parse(maxValueMatch.Value);

                        if (maxValueInt > values.Count)
                            throw new ArgumentException("It is not possible to select more values than those provided");

                        for (int j = 0; j < maxValueInt; j++)
                        {
                            double maxVal = values.Max();
                            result += maxVal;
                            values.Remove(maxVal);
                        }

                        stackDouble.Push(result);
                    }
                    else
                    {
                        values.Add(stackDouble.Pop());
                    }
                }
            }

            projection.FinalGrade = stackDouble.Peek();
            _context.Projections.Update(projection);
            _context.SaveChanges();
        }
    }
}
