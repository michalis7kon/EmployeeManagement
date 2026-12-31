using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Dtos;
using EmployeeManagement.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public DepartmentsController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/departments?search=it
    [HttpGet]
    public async Task<ActionResult<List<DepartmentDto>>> GetAll(string? search)
    {
        IQueryable<Department> query = _db.Departments;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(d =>
                EF.Functions.Like(d.Name, pattern) ||
                EF.Functions.Like(d.Description, pattern));
        }

        var departments = await query
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description
            })
            .ToListAsync();

        return Ok(departments);
    }

    // GET api/departments/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<DepartmentDto>> GetById(Guid id)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department == null)
            return NotFound();

        return Ok(ToDto(department));
    }

    // POST api/departments
    [HttpPost]
    public async Task<ActionResult<DepartmentDto>> Create(SaveDepartmentDto dto)
    {
        var department = new Department
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _db.Departments.Add(department);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = department.Id }, ToDto(department));
    }

    // PUT api/departments/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, SaveDepartmentDto dto)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department == null)
            return NotFound();

        department.Name = dto.Name;
        department.Description = dto.Description;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/departments/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department == null)
            return NotFound();

        var hasEmployees = await _db.Employees
            .IgnoreQueryFilters()
            .AnyAsync(e => e.DepartmentId == id);

        if (hasEmployees)
            return Conflict("Το τμήμα έχει υπαλλήλους και δεν μπορεί να διαγραφεί.");

        _db.Departments.Remove(department);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // Μετατρέπει το entity σε DTO
    private static DepartmentDto ToDto(Department d) => new DepartmentDto
    {
        Id = d.Id,
        Name = d.Name,
        Description = d.Description
    };
}