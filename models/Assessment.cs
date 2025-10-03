using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MediasAPI.Models
{
    [Table("assessment")]
    public class Assessment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [MinLength(1)]
        public string Identifier { get; set; }

        public double Grade { get; set; } = 0.00;

        [Required] 
        public double MaxValue { get; set; } = 10.00;

        public double RequiredGrade { get; set; }

        public bool Fixed { get; set; } = false;

    
    [Required]
        public Projection Projection { get; set; }

        public long ProjectionId { get; set; } 

    
        public Assessment(string identifier, double grade, double maxValue, Projection projection)
        {
            Identifier = identifier;
            Grade = grade;
            MaxValue = maxValue;
            Projection = projection;
        }

        public Assessment()
        {
        }
    }
}
