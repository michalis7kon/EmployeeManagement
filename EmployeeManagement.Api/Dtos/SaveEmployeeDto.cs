using EmployeeManagement.Api.Entities;

namespace EmployeeManagement.Api.Dtos;

public class SaveEmployeeDto
{
    /// <summary>Το όνομα του υπαλλήλου</summary>
    /// <example>Eleni</example>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Το επώνυμο του υπαλλήλου</summary>
    /// <example>Dimitriou</example>
    public string LastName { get; set; } = string.Empty;

    /// <summary>Πρέπει να είναι μοναδικό</summary>
    /// <example>eleni@example.com</example>
    public string Email { get; set; } = string.Empty;

    /// <summary>0 = Inactive, 1 = Active</summary>
    /// <example>1</example>
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

    /// <summary>Ημερομηνία πρόσληψης</summary>
    /// <example>2026-12-01</example>
    public DateOnly HireDate { get; set; }

    /// <summary>Προαιρετικές σημειώσεις</summary>
    /// <example>Ξεκινάει με μερική απασχόληση</example>
    public string? Notes { get; set; }

    /// <summary>Το Id του τμήματος, από το GET /api/departments</summary>
    public Guid DepartmentId { get; set; }

    /// <summary>Τα Id των projects, από το GET /api/projects</summary>
    /// <example>[]</example>
    public List<Guid> ProjectIds { get; set; } = new();
}