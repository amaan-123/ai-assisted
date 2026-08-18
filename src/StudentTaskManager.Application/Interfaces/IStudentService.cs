using StudentTaskManager.Application.Models;

namespace StudentTaskManager.Application.Interfaces
{
    public interface IStudentService
    {
        Task<StudentDto> CreateAsync(CreateStudentRequest request);
        Task<StudentDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<StudentDto>> GetAllAsync();
    }
}
