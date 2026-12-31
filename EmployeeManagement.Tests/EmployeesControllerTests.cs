using EmployeeManagement.Api.Controllers;
using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Dtos;
using EmployeeManagement.Api.Entities;
using EmployeeManagement.Api.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EmployeeManagement.Tests;

public class EmployeesControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly EmployeesController _controller;
    private readonly Department _department;

    // Τρέχει πριν από κάθε test: άδεια βάση με ένα τμήμα και μία υπάλληλο
    public EmployeesControllerTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();

        _department = new Department { Name = "IT" };
        _db.Employees.Add(new Employee
        {
            FirstName = "Maria",
            LastName = "Papadopoulou",
            Email = "maria@example.com",
            Department = _department
        });
        _db.SaveChanges();

        // Δίνουμε και τον validator
        _controller = new EmployeesController(_db, new SaveEmployeeDtoValidator());
    }

    [Fact]
    public async Task Create_AddsEmployee_WhenDataIsValid()
    {
        var dto = new SaveEmployeeDto
        {
            FirstName = "Nikos",
            LastName = "Georgiou",
            Email = "nikos@example.com",
            HireDate = new DateOnly(2026, 12, 1),
            DepartmentId = _department.Id
        };

        var result = await _controller.Create(dto);

        Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(2, await _db.Employees.CountAsync());
    }

    [Fact]
    public async Task Create_ReturnsConflict_WhenEmailAlreadyExists()
    {
        var dto = new SaveEmployeeDto
        {
            FirstName = "Maria",
            LastName = "Ioannou",
            Email = "maria@example.com",
            HireDate = new DateOnly(2026, 12, 1),
            DepartmentId = _department.Id
        };

        var result = await _controller.Create(dto);

        Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.Equal(1, await _db.Employees.CountAsync());
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenDepartmentDoesNotExist()
    {
        var dto = new SaveEmployeeDto
        {
            FirstName = "Nikos",
            LastName = "Georgiou",
            Email = "nikos@example.com",
            HireDate = new DateOnly(2026, 12, 1),
            DepartmentId = Guid.NewGuid()
        };

        var result = await _controller.Create(dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    // Ελέγχει ότι ο controller χρησιμοποιεί τον validator
    [Fact]
    public async Task Create_ReturnsBadRequest_WhenEmailIsInvalid()
    {
        var dto = new SaveEmployeeDto
        {
            FirstName = "Nikos",
            LastName = "Georgiou",
            Email = "abc",
            HireDate = new DateOnly(2026, 12, 1),
            DepartmentId = _department.Id
        };

        var result = await _controller.Create(dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(1, await _db.Employees.CountAsync());
    }

    // Τρέχει μετά από κάθε test: καθαρίζει
    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}