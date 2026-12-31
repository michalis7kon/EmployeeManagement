using EmployeeManagement.Api.Entities;

namespace EmployeeManagement.Api.Dtos;

public class EmployeeDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public EmployeeStatus Status { get; set; }
    public DateOnly HireDate { get; set; }
    public string? Notes { get; set; }
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public List<string> Projects { get; set; } = new();
}