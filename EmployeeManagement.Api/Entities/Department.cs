namespace EmployeeManagement.Api.Entities;

public class Department
{
    public Guid Id { get; set; }  // Guid =  key
    public string Name { get; set; } = string.Empty;  // string.Empty is not null
    public string? Description { get; set; }  // string? can null

    // Ένα τμήμα έχει πολλούς υπαλλήλους
    public List<Employee> Employees { get; set; } = new();
}