using System.ComponentModel.DataAnnotations;

namespace StudentTaskManager.Application.Models
{
    public class CreateTaskRequest
    {
        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string? Title { get; set; }

        public string? Description { get; set; }

        [Required]
        public DateTimeOffset? DueDate { get; set; }

        [Required]
        public Guid? StudentId { get; set; }
    }
}
