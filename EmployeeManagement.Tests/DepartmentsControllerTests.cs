using EmployeeManagement.Api.Controllers;
using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EmployeeManagement.Tests;

public class DepartmentsControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly DepartmentsController _controller;

    // Τρέχει πριν από κάθε test: φτιάχνει μια άδεια βάση στη μνήμη
    public DepartmentsControllerTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        _controller = new DepartmentsController(_db);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenDepartmentDoesNotExist()
    {
        var result = await _controller.GetById(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Delete_RemovesDepartment_WhenItHasNoEmployees()
    {
        // Arrange: ετοιμάζουμε τα δεδομένα
        var department = new Department { Name = "Marketing" };
        _db.Departments.Add(department);
        await _db.SaveChangesAsync();

        // Act: καλούμε αυτό που ελέγχουμε
        var result = await _controller.Delete(department.Id);

        // Assert: ελέγχουμε το αποτέλεσμα
        Assert.IsType<NoContentResult>(result);
        Assert.Equal(0, await _db.Departments.CountAsync());
    }

    [Fact]
    public async Task Delete_ReturnsConflict_WhenDepartmentHasEmployees()
    {
        var department = new Department { Name = "IT" };
        _db.Employees.Add(new Employee
        {
            FirstName = "Maria",
            LastName = "Papadopoulou",
            Email = "maria@example.com",
            Department = department
        });
        await _db.SaveChangesAsync();

        var result = await _controller.Delete(department.Id);

        Assert.IsType<ConflictObjectResult>(result);
        Assert.Equal(1, await _db.Departments.CountAsync());
    }

    // Τρέχει μετά από κάθε test: καθαρίζει
    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}