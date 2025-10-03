using System.ComponentModel.DataAnnotations;

namespace MediasAPI.Dtos
{
    public class RequestCourseDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string AverageMethod { get; set; } = string.Empty;

        public double CutOffGrade { get; set; }
    }
}
