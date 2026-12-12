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
public class ClientsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ClientsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var clients = await _context.Clients
            .Where(client => client.UserId == userId)
            .Include(client => client.Projects)
            .Include(client => client.Invoices)
                .ThenInclude(invoice => invoice.Payments)
            .OrderBy(client => client.Name)
            .ToListAsync();

        return Ok(clients.Select(MapClient));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var client = await _context.Clients
            .Where(client => client.Id == id && client.UserId == userId)
            .Include(client => client.Projects)
            .Include(client => client.Invoices)
                .ThenInclude(invoice => invoice.Payments)
            .FirstOrDefaultAsync();

        if (client == null)
            return NotFound();

        return Ok(MapClient(client));
    }

    [HttpPost]
    public async Task<IActionResult> Create(ClientRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var client = new Client
        {
            Name = request.Name.Trim(),
            Company = request.Company?.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone?.Trim(),
            Address = request.Address?.Trim(),
            City = request.City?.Trim(),
            State = request.State?.Trim(),
            PostalCode = request.PostalCode?.Trim(),
            UserId = userId
        };

        _context.Clients.Add(client);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = client.Id },
            MapClient(client)
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ClientRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var client = await _context.Clients.FirstOrDefaultAsync(
            client => client.Id == id && client.UserId == userId
        );

        if (client == null)
            return NotFound();

        client.Name = request.Name.Trim();
        client.Company = request.Company?.Trim();
        client.Email = request.Email.Trim();
        client.Phone = request.Phone?.Trim();
        client.Address = request.Address?.Trim();
        client.City = request.City?.Trim();
        client.State = request.State?.Trim();
        client.PostalCode = request.PostalCode?.Trim();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var client = await _context.Clients.FirstOrDefaultAsync(
            client => client.Id == id && client.UserId == userId
        );

        if (client == null)
            return NotFound();

        var hasProjects = await _context.Projects
            .AnyAsync(project => project.ClientId == id);

        var hasInvoices = await _context.Invoices
            .AnyAsync(invoice => invoice.ClientId == id);

        if (hasProjects || hasInvoices)
        {
            return Conflict(new
            {
                message = "This client cannot be deleted because they have existing projects or invoices."
            });
        }

        _context.Clients.Remove(client);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static ClientResponse MapClient(Client client)
    {
        var amountDue = client.Invoices
            .Where(invoice => invoice.Status != "Draft")
            .Sum(invoice =>
                Math.Max(
                    0,
                    invoice.Total - invoice.Payments.Sum(payment => payment.Amount)
                )
            );

        return new ClientResponse
        {
            Id = client.Id,
            Name = client.Name,
            Company = client.Company,
            Email = client.Email,
            Phone = client.Phone,
            Address = client.Address,
            City = client.City,
            State = client.State,
            PostalCode = client.PostalCode,
            Projects = client.Projects.Count,
            AmountDue = amountDue
        };
    }
}