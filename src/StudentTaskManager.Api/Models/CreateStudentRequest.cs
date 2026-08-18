using System.ComponentModel.DataAnnotations;

namespace StudentTaskManager.Api.Models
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
