using System.ComponentModel.DataAnnotations;

namespace BtkAkademi.Models
{
    public class Candidate
    {
        [Required(ErrorMessage = "E-mail is required")]
        public string? Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required")]
        public string? FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        public string? LastName { get; set; } = string.Empty;

        public int? Age { get; set; }
        public string? SelectedCourse { get; set; } = string.Empty;
        public DateTime? ApplyAt { get; set; } 

        public Candidate()
        {
            ApplyAt = DateTime.Now;
        }
    } 
}