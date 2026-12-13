using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Papertrail.API.DTOs;
using Papertrail.Data.Data;
using Papertrail.Data.Models;

namespace Papertrail.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProjectsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectResponse>>> GetProjects()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var projects = await _context.Projects
            .AsNoTracking()
            .Where(project => project.Client != null &&
                              project.Client.UserId == userId)
            .OrderBy(project => project.Name)
            .Select(project => new ProjectResponse
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                DueDate = project.DueDate,
                Status = project.Status,
                ClientId = project.ClientId
            })
            .ToListAsync();

        return Ok(projects);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectResponse>> GetProject(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var project = await _context.Projects
            .AsNoTracking()
            .Where(project => project.Id == id &&
                              project.Client != null &&
                              project.Client.UserId == userId)
            .Select(project => new ProjectResponse
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                DueDate = project.DueDate,
                Status = project.Status,
                ClientId = project.ClientId
            })
            .FirstOrDefaultAsync();

        if (project == null)
            return NotFound();

        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectResponse>> CreateProject(
        ProjectRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (request.DueDate.Date < request.StartDate.Date)
            return BadRequest(new { message = "The due date cannot be before the start date." });

        var clientExists = await _context.Clients
            .AnyAsync(client => client.Id == request.ClientId &&
                                client.UserId == userId);

        if (!clientExists)
            return BadRequest(new { message = "The selected client was not found." });

        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            StartDate = request.StartDate,
            DueDate = request.DueDate,
            Status = request.Status,
            ClientId = request.ClientId
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        var response = new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            StartDate = project.StartDate,
            DueDate = project.DueDate,
            Status = project.Status,
            ClientId = project.ClientId
        };

        return CreatedAtAction(
            nameof(GetProject),
            new { id = project.Id },
            response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProject(
        int id,
        ProjectRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (request.DueDate.Date < request.StartDate.Date)
            return BadRequest(new { message = "The due date cannot be before the start date." });

        var project = await _context.Projects
            .FirstOrDefaultAsync(project => project.Id == id &&
                                             project.Client != null &&
                                             project.Client.UserId == userId);

        if (project == null)
            return NotFound();

        var clientExists = await _context.Clients
            .AnyAsync(client => client.Id == request.ClientId &&
                                client.UserId == userId);

        if (!clientExists)
            return BadRequest(new { message = "The selected client was not found." });

        project.Name = request.Name;
        project.Description = request.Description;
        project.StartDate = request.StartDate;
        project.DueDate = request.DueDate;
        project.Status = request.Status;
        project.ClientId = request.ClientId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var project = await _context.Projects
            .FirstOrDefaultAsync(project => project.Id == id &&
                                             project.Client != null &&
                                             project.Client.UserId == userId);

        if (project == null)
            return NotFound();

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}