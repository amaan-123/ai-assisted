using Microsoft.EntityFrameworkCore;
using StudentTaskManager.Application.Interfaces;
using StudentTaskManager.Application.Models;
using StudentTaskManager.Infrastructure;
using StudentTaskManager.Domain.Entities;

namespace StudentTaskManager.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _db;

        public TaskService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<TaskDto> CreateAsync(CreateTaskRequest request)
        {
            // Ensure student exists
            var student = await _db.Students.FindAsync(request.StudentId);
            if (student is null) throw new InvalidOperationException("Student does not exist");

            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                Title = request.Title!,
                Description = request.Description,
                DueDate = request.DueDate!.Value,
                IsCompleted = false,
                StudentId = request.StudentId!.Value,
                CreatedAt = DateTimeOffset.UtcNow
            };

            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                IsCompleted = task.IsCompleted,
                StudentId = task.StudentId,
                CreatedAt = task.CreatedAt
            };
        }

        public async Task<IEnumerable<TaskDto>> GetAllAsync()
        {
            return await _db.Tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                IsCompleted = t.IsCompleted,
                StudentId = t.StudentId,
                CreatedAt = t.CreatedAt
            }).ToListAsync();
        }

        public async Task<TaskDto?> GetByIdAsync(Guid id)
        {
            var t = await _db.Tasks.FindAsync(id);
            if (t is null) return null;
            return new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                IsCompleted = t.IsCompleted,
                StudentId = t.StudentId,
                CreatedAt = t.CreatedAt
            };
        }

        public async Task<bool> MarkCompleteAsync(Guid id)
        {
            var t = await _db.Tasks.FindAsync(id);
            if (t is null) return false;
            t.IsCompleted = true;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var t = await _db.Tasks.FindAsync(id);
            if (t is null) return false;
            _db.Tasks.Remove(t);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
