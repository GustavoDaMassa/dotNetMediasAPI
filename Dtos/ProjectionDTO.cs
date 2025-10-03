using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediasAPI.Dtos
{
    public class ProjectionDTO
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "O campo Name é obrigatório.")]
        public string Name { get; set; } = string.Empty;

        public List<AssessmentDTO> Assessment { get; set; } = new List<AssessmentDTO>();

        public double FinalGrade { get; set; }

        public string CourseName { get; set; } = string.Empty;

        // Construtor vazio
        public ProjectionDTO() { }

        // Construtor com campos principais
        public ProjectionDTO(long id, string name, List<AssessmentDTO> assessment, double finalGrade)
        {
            Id = id;
            Name = name;
            Assessment = assessment;
            FinalGrade = finalGrade;
        }
    }
}
