using System.ComponentModel.DataAnnotations;

namespace DemoApiDevSecOps.Dtos
{
    public class CreateSectionDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int Id { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 1)]        
        public string Name { get; set; } = "";
    }
}
