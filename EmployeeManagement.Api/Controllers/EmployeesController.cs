using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Dtos;
using EmployeeManagement.Api.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IValidator<SaveEmployeeDto> _validator;

    //  ζητάμε και τον validator
    public EmployeesController(AppDbContext db, IValidator<SaveEmployeeDto> validator)
    {
        _db = db;
        _validator = validator;
    }

    // GET api/employees?search=maria&page=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<PagedResult<EmployeeDto>>> GetAll(
        string? search,
        [Range(1, 10000)] int page = 1,
        [Range(1, 100)] int pageSize = 10)
    {
        IQueryable<Employee> query = _db.Employees
            .Include(e => e.Department)
            .Include(e => e.Projects);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(e =>
                EF.Functions.Like(e.FirstName, pattern) ||
                EF.Functions.Like(e.LastName, pattern) ||
                EF.Functions.Like(e.Email, pattern));
        }

        var totalCount = await query.CountAsync();

        var employees = await query
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new PagedResult<EmployeeDto>
        {
            Items = employees.Select(ToDto).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        });
    }

    // GET api/employees/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDto>> GetById(Guid id)
    {
        var employee = await _db.Employees
            .Include(e => e.Department)
            .Include(e => e.Projects)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            return NotFound();

        return Ok(ToDto(employee));
    }

    // POST api/employees
    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> Create(SaveEmployeeDto dto)
    {
        //  ελέγχουμε τα στοιχεία πριν από οτιδήποτε άλλο
        var validation = await _validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        var department = await _db.Departments.FindAsync(dto.DepartmentId);
        if (department == null)
            return BadRequest("Το τμήμα δεν υπάρχει.");

        var email = dto.Email.ToLower();
        if (await _db.Employees.AnyAsync(e => e.Email == email))
            return Conflict("Υπάρχει ήδη υπάλληλος με αυτό το email.");

        var projects = await _db.Projects
            .Where(p => dto.ProjectIds.Contains(p.Id))
            .ToListAsync();

        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = email,
            Status = dto.Status,
            HireDate = dto.HireDate,
            Notes = dto.Notes,
            Department = department,
            Projects = projects
        };

        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = employee.Id }, ToDto(employee));
    }

    // PUT api/employees/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, SaveEmployeeDto dto)
    {
        //  ο ίδιος έλεγχος και στην αλλαγή
        var validation = await _validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        var employee = await _db.Employees
            .Include(e => e.Projects)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            return NotFound();

        var department = await _db.Departments.FindAsync(dto.DepartmentId);
        if (department == null)
            return BadRequest("Το τμήμα δεν υπάρχει.");

        var email = dto.Email.ToLower();
        if (await _db.Employees.AnyAsync(e => e.Email == email && e.Id != id))
            return Conflict("Υπάρχει ήδη υπάλληλος με αυτό το email.");

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = email;
        employee.Status = dto.Status;
        employee.HireDate = dto.HireDate;
        employee.Notes = dto.Notes;
        employee.Department = department;
        employee.Projects = await _db.Projects
            .Where(p => dto.ProjectIds.Contains(p.Id))
            .ToListAsync();

        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/employees/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var employee = await _db.Employees.FindAsync(id);
        if (employee == null)
            return NotFound();

        // Soft delete: δεν σβήνουμε, μόνο μαρκάρουμε
        employee.IsDeleted = true;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // Μετατρέπει το entity σε DTO
    private static EmployeeDto ToDto(Employee e) => new EmployeeDto
    {
        Id = e.Id,
        FirstName = e.FirstName,
        LastName = e.LastName,
        Email = e.Email,
        Status = e.Status,
        HireDate = e.HireDate,
        Notes = e.Notes,
        DepartmentId = e.DepartmentId,
        DepartmentName = e.Department.Name,
        Projects = e.Projects.Select(p => p.Name).ToList()
    };
}