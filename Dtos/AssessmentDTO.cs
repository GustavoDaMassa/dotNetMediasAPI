using System.ComponentModel.DataAnnotations;

namespace MediasAPI.Dtos
{
    public class AssessmentDTO
    {
        public long Id { get; set; }

        [Required(ErrorMessage = "O campo Identifier é obrigatório.")]
        public string Identifier { get; set; } = string.Empty;

        public double Grade { get; set; }

        public double RequiredGrade { get; set; }

        // Construtor vazio
        public AssessmentDTO() { }

        // Construtor com todos os campos
        public AssessmentDTO(long id, string identifier, double grade, double requiredGrade)
        {
            Id = id;
            Identifier = identifier;
            Grade = grade;
            RequiredGrade = requiredGrade;
        }
    }
}
