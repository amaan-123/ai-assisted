using System.ComponentModel.DataAnnotations;

namespace StudentTaskManager.Application.Models
{
    public class CreateStudentRequest
    {
        [Required]
        public string? Name { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }
    }
}
