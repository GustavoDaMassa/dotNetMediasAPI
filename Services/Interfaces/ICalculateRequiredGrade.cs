using MediasAPI.Models;

namespace MediasAPI.Services.Interfaces
{
    public interface ICalculateRequiredGrade
    {
    Task CalculateRequiredGrade(Projection projection, Course course);
    }
}
