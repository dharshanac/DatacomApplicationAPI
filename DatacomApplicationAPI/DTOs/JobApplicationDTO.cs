using System.ComponentModel.DataAnnotations;

namespace DatacomApplicationAPI.DTOs
{
    public class JobApplicationDTO
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        public string Position { get; set; } = string.Empty;

        public DateTime DateApplied { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Applied";
    }
}
