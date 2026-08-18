using Microsoft.EntityFrameworkCore;
using StudentTaskManager.Domain.Entities;

namespace StudentTaskManager.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<TaskItem> Tasks { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(b =>
            {
                b.HasKey(s => s.Id);
                b.Property(s => s.Name).IsRequired();
                b.Property(s => s.Email).IsRequired();
                b.HasIndex(s => s.Email).IsUnique();
            });

            modelBuilder.Entity<TaskItem>(b =>
            {
                b.HasKey(t => t.Id);
                b.Property(t => t.Title).IsRequired();
                b.Property(t => t.DueDate).IsRequired();
                b.Property(t => t.IsCompleted).HasDefaultValue(false).IsRequired();
                b.HasOne(t => t.Student).WithMany(s => s.Tasks).HasForeignKey(t => t.StudentId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
