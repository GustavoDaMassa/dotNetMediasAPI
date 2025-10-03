using System.ComponentModel.DataAnnotations;

namespace MediasAPI.Dtos
{
    public class CourseDTO
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "O campo Name é obrigatório.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "O campo AverageMethod é obrigatório.")]
        public string AverageMethod { get; set; }

        public double CutOffGrade { get; set; } = 6.00;
    }
}
