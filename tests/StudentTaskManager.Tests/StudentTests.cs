using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentTaskManager.Infrastructure;
using StudentTaskManager.Application.Services;
using StudentTaskManager.Application.Models;
using Xunit;

namespace StudentTaskManager.Tests;

public class StudentTests
{
    private AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite("DataSource=:memory:").Options;
        var ctx = new AppDbContext(options);
        ctx.Database.OpenConnection();
        ctx.Database.EnsureCreated();
        return ctx;
    }

    [Fact]
    public async Task CreatingValidStudent_ReturnsStudentDto()
    {
        using var ctx = CreateInMemoryContext();
        var svc = new StudentService(ctx);

        var req = new CreateStudentRequest { Name = "Alice", Email = "alice@example.com" };
        var result = await svc.CreateAsync(req);

        Assert.NotNull(result);
        Assert.Equal(req.Name, result.Name);
        Assert.Equal(req.Email, result.Email);
    }

    [Fact]
    public async Task CreatingStudent_WithDuplicateEmail_Throws()
    {
        using var ctx = CreateInMemoryContext();
        var svc = new StudentService(ctx);

        var req = new CreateStudentRequest { Name = "Bob", Email = "bob@example.com" };
        var first = await svc.CreateAsync(req);

        await Assert.ThrowsAsync<InvalidOperationException>(async () => await svc.CreateAsync(req));
    }
}
