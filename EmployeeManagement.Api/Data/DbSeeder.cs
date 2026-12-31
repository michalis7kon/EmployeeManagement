using EmployeeManagement.Api.Entities;

namespace EmployeeManagement.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Αν υπάρχουν ήδη δεδομένα, δεν κάνουμε τίποτα
        if (db.Departments.Any())
            return;

        var it = new Department { Name = "IT", Description = "Τμήμα πληροφορικής" };
        var hr = new Department { Name = "HR" };

        var website = new Project { Name = "Website", StartDate = new DateOnly(2026, 1, 15) };
        var mobileApp = new Project { Name = "Mobile App", StartDate = new DateOnly(2026, 6, 1) };

        var maria = new Employee
        {
            FirstName = "Maria",
            LastName = "Papadopoulou",
            Email = "maria@example.com",
            HireDate = new DateOnly(2024, 3, 1),
            Department = it,
            Projects = { website, mobileApp }
        };

        var giorgos = new Employee
        {
            FirstName = "Giorgos",
            LastName = "Nikolaou",
            Email = "giorgos@example.com",
            HireDate = new DateOnly(2025, 9, 10),
            Department = hr,
            Projects = { website }
        };

        db.Employees.AddRange(maria, giorgos);
        db.SaveChanges();
    }
}