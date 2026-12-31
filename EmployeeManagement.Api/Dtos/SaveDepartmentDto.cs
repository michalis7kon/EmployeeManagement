using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Dtos;

public class SaveDepartmentDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
}