using System.ComponentModel.DataAnnotations;

namespace DatacomApplicationAPI.DTOs
{
    public class CreateJobApplicationDTO
    {
        [Required]
        public string CompanyName { get; set; } = string.Empty;
        
        [Required]
        public string Position { get; set; } = string.Empty;

    }
}
