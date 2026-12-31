using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Dtos;
using EmployeeManagement.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProjectsController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/projects?search=website
    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAll(string? search)
    {
        IQueryable<Project> query = _db.Projects;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(p =>
                EF.Functions.Like(p.Name, pattern) ||
                EF.Functions.Like(p.Description, pattern));
        }

        var projects = await query.ToListAsync();

        return Ok(projects.Select(ToDto).ToList());
    }

    // GET api/projects/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDto>> GetById(Guid id)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project == null)
            return NotFound();

        return Ok(ToDto(project));
    }

    // POST api/projects
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(SaveProjectDto dto)
    {
        if (dto.StartDate == default)
            return BadRequest("Η ημερομηνία έναρξης είναι υποχρεωτική.");

        if (dto.EndDate < dto.StartDate)
            return BadRequest("Η λήξη δεν μπορεί να είναι πριν από την έναρξη.");

        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = project.Id }, ToDto(project));
    }

    // PUT api/projects/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, SaveProjectDto dto)
    {
        if (dto.StartDate == default)
            return BadRequest("Η ημερομηνία έναρξης είναι υποχρεωτική.");

        if (dto.EndDate < dto.StartDate)
            return BadRequest("Η λήξη δεν μπορεί να είναι πριν από την έναρξη.");

        var project = await _db.Projects.FindAsync(id);
        if (project == null)
            return NotFound();

        project.Name = dto.Name;
        project.Description = dto.Description;
        project.StartDate = dto.StartDate;
        project.EndDate = dto.EndDate;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/projects/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project == null)
            return NotFound();

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // Μετατρέπει το entity σε DTO
    private static ProjectDto ToDto(Project p) => new ProjectDto
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        StartDate = p.StartDate,
        EndDate = p.EndDate
    };
}