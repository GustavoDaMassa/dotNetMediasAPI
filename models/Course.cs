using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediasAPI.Models
{
    [Table("course")]
    public class Course
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        // Many-to-One: muitos cursos pertencem a um usuário
    [Required]
        public User User { get; set; }
        public long UserId { get; set; }  // chave estrangeira explícita

        [Required]
        public string Name { get; set; }

        // One-to-Many: um curso tem várias projeções
        public ICollection<Projection> Projections { get; set; } = new List<Projection>();

        [Required]
        public string AverageMethod { get; set; }

        public double CutOffGrade { get; set; } = 6.00;
    }

}
