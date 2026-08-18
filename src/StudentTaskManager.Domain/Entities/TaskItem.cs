namespace StudentTaskManager.Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTimeOffset DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public Guid StudentId { get; set; }
        public Student? Student { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }
}
