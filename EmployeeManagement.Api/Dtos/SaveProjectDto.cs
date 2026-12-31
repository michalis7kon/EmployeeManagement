using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Dtos;

public class SaveProjectDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}