using StudentTaskManager.Application.Models;

namespace StudentTaskManager.Application.Interfaces
{
    public interface ITaskService
    {
        Task<TaskDto> CreateAsync(CreateTaskRequest request);
        Task<TaskDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<TaskDto>> GetAllAsync();
        Task<bool> MarkCompleteAsync(Guid id);
        Task<bool> DeleteAsync(Guid id);
    }
}
