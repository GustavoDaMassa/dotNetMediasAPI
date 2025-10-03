using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediasAPI.Models
{
    [Table("projection")]
    public class Projection
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        // Many-to-One: várias projeções pertencem a um curso
    [Required]
        public Course Course { get; set; }
        public long CourseId { get; set; }

        // One-to-Many: uma projeção tem várias avaliações
        public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();

        [Required]
        public string Name { get; set; } = string.Empty;

        public double FinalGrade { get; set; }

        // Construtores
        public Projection() { }

        public Projection(Course course, string name)
        {
            Course = course;
            Name = name;
        }

        // Método utilitário para adicionar avaliações
        public void AddAssessment(Assessment assessment)
        {
            Assessments.Add(assessment);
        }
    }
}
