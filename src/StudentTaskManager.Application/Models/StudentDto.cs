namespace StudentTaskManager.Application.Models
{
    public class StudentDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
