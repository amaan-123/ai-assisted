using Microsoft.EntityFrameworkCore;
using StudentTaskManager.Application.Interfaces;
using StudentTaskManager.Application.Models;
using StudentTaskManager.Infrastructure;
using StudentTaskManager.Domain.Entities;

namespace StudentTaskManager.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _db;

        public StudentService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<StudentDto> CreateAsync(CreateStudentRequest request)
        {
            // enforce uniqueness
            var exists = await _db.Students.AnyAsync(s => s.Email == request.Email);
            if (exists) throw new InvalidOperationException("Email already exists");

            var student = new Student
            {
                Id = Guid.NewGuid(),
                Name = request.Name!,
                Email = request.Email!,
                CreatedAt = DateTimeOffset.UtcNow
            };

            _db.Students.Add(student);
            await _db.SaveChangesAsync();

            return new StudentDto { Id = student.Id, Name = student.Name, Email = student.Email, CreatedAt = student.CreatedAt };
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            return await _db.Students.Select(s => new StudentDto { Id = s.Id, Name = s.Name, Email = s.Email, CreatedAt = s.CreatedAt }).ToListAsync();
        }

        public async Task<StudentDto?> GetByIdAsync(Guid id)
        {
            var s = await _db.Students.FindAsync(id);
            if (s is null) return null;
            return new StudentDto { Id = s.Id, Name = s.Name, Email = s.Email, CreatedAt = s.CreatedAt };
        }
    }
}
