using EmployeeManagement.Api.Controllers;
using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EmployeeManagement.Tests;

public class ProjectsControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly ProjectsController _controller;

    public ProjectsControllerTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        _controller = new ProjectsController(_db);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenEndDateIsBeforeStartDate()
    {
        var dto = new SaveProjectDto
        {
            Name = "Test",
            StartDate = new DateOnly(2026, 12, 1),
            EndDate = new DateOnly(2026, 1, 1)
        };

        var result = await _controller.Create(dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(0, await _db.Projects.CountAsync());
    }

    [Fact]
    public async Task Create_AddsProject_WhenEndDateIsMissing()
    {
        var dto = new SaveProjectDto
        {
            Name = "Website",
            StartDate = new DateOnly(2026, 12, 1)
        };

        var result = await _controller.Create(dto);

        Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(1, await _db.Projects.CountAsync());
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}