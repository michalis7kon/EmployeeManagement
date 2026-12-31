using EmployeeManagement.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Project> Projects { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ένα τμήμα έχει πολλούς υπαλλήλους
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Πολλοί υπάλληλοι σε πολλά projects
        modelBuilder.Entity<Employee>()
            .HasMany(e => e.Projects)
            .WithMany(p => p.Employees);

        // Δύο υπάλληλοι δεν έχουν το ίδιο email
        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.Email)
            .IsUnique()
            .HasFilter("IsDeleted = 0"); //  οι διαγραμμένοι δεν μετράνε

        //  κρύβει τους διαγραμμένους από όλα τα ερωτήματα
        modelBuilder.Entity<Employee>()
            .HasQueryFilter(e => !e.IsDeleted);
    }
}