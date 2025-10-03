using System.ComponentModel.DataAnnotations;

namespace MediasAPI.Dtos
{
    public class EmailUpdateDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
