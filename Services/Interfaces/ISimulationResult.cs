using MediasAPI.Models;
using System.Collections.Generic;

namespace MediasAPI.Services.Interfaces
{
    public interface ISimulationResult
    {
        double Simulate(double requiredGrade, Projection projection, List<string> polishNotation);
    }
}
