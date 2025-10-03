using System.ComponentModel.DataAnnotations;

namespace MediasAPI.Dtos
{
    public class StringRequestDTO
    {
        [Required]
        public string String { get; set; } = string.Empty;
    }
}
