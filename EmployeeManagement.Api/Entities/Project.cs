namespace EmployeeManagement.Api.Entities;


public class Project
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    // Σε ένα project δουλεύουν πολλοί υπάλληλοι
    public List<Employee> Employees { get; set; } = new();
}