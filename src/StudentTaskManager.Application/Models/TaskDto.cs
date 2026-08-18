namespace StudentTaskManager.Application.Models
{
    public class TaskDto
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public Guid StudentId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
