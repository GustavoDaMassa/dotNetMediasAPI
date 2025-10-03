using MediasAPI.Models;

namespace MediasAPI.Services.Interfaces
{
    public interface ICalculateFinalGrade
    {
        void CalculateResult(Projection projection, string averageMethod);
    }
}
