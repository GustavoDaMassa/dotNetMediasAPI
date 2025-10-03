using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MediasAPI.Data;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;

namespace MediasAPI.Services.Impl
{
    public class SimulationImpl : ISimulationResult
    {
        private readonly AppDbContext _dbContext;

        public SimulationImpl(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public double Simulate(double requiredGrade, Projection projection, List<string> polishNotation)
        {
            var stackDouble = new Stack<double>();
            var values = new List<double>();

            for (int i = 0; i < polishNotation.Count; i++)
            {
                string token = polishNotation[i];

                // Número literal
                if (Regex.IsMatch(token, @"(\d+(([.,])?\d+)?)"))
                {
                    stackDouble.Push(double.Parse(token.Replace(",", ".")));
                }
                // Identificador de avaliação
                else if (Regex.IsMatch(token, @"\w*[A-Za-z]\w*(\[(\d+(([.,])?\d+)?)])?"))
                {
                    var identifier = Regex.Replace(token, @"(\[(\d+(([.,])?\d+)?)])?", "");
                    var assessment = _dbContext.Assessments
                        .First(a => a.ProjectionId == projection.Id && a.Identifier == identifier);

                    stackDouble.Push(assessment.Fixed 
                        ? assessment.Grade 
                        : Math.Min(requiredGrade, assessment.MaxValue));
                }
                // Operadores
                else if (Regex.IsMatch(token, @"[+*\\-/]"))
                {
                    double b = stackDouble.Pop();
                    double a = stackDouble.Pop();
                    switch (token)
                    {
                        case "+": stackDouble.Push(a + b); break;
                        case "-": stackDouble.Push(a - b); break;
                        case "*": stackDouble.Push(a * b); break;
                        case "/":
                            if (b == 0) throw new ArgumentException("Cannot divide by zero");
                            stackDouble.Push(a / b);
                            break;
                    }
                }
                // @M operador especial
                else if (Regex.IsMatch(token, @"@M(\[\d+]\\()?"))
                {
                    double result = 0;
                    values.Add(stackDouble.Pop());

                    var match = Regex.Match(token.Replace(" ", ""), @"(?<=\[)\d+");
                    int maxValueInt = match.Success ? int.Parse(match.Value) : 1;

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

            return stackDouble.Peek();
        }
    }
}
