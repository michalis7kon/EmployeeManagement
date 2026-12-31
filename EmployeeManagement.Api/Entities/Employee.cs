namespace EmployeeManagement.Api.Entities;

public class Employee
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
    public DateOnly HireDate { get; set; }
    public string? Notes { get; set; }

    // true όταν ο υπάλληλος έχει διαγραφεί
    public bool IsDeleted { get; set; }

    // Κάθε υπάλληλος ανήκει σε ένα τμήμα
    public Guid DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    // Ένας υπάλληλος δουλεύει σε πολλά projects
    public List<Project> Projects { get; set; } = new();
}