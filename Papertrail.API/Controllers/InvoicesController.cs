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
public class InvoicesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public InvoicesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<InvoiceResponse>>> GetInvoices()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var invoices = await _context.Invoices
            .Include(invoice => invoice.Items)
            .Where(invoice => invoice.Client != null &&
                              invoice.Client.UserId == userId)
            .OrderByDescending(invoice => invoice.IssueDate)
            .ToListAsync();

        return Ok(invoices.Select(MapInvoice));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InvoiceResponse>> GetInvoice(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var invoice = await _context.Invoices
            .Include(invoice => invoice.Items)
            .FirstOrDefaultAsync(invoice =>
                invoice.Id == id &&
                invoice.Client != null &&
                invoice.Client.UserId == userId);

        if (invoice == null)
            return NotFound();

        return Ok(MapInvoice(invoice));
    }

    [HttpPost]
    public async Task<ActionResult<InvoiceResponse>> CreateInvoice(
        InvoiceRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (request.DueDate.Date < request.IssueDate.Date)
            return BadRequest(new
            {
                message = "The due date cannot be before the issue date."
            });

        var clientExists = await _context.Clients
            .AnyAsync(client =>
                client.Id == request.ClientId &&
                client.UserId == userId);

        if (!clientExists)
            return BadRequest(new
            {
                message = "The selected client was not found."
            });

        if (request.ProjectId.HasValue)
        {
            var projectExists = await _context.Projects
                .AnyAsync(project =>
                    project.Id == request.ProjectId.Value &&
                    project.ClientId == request.ClientId &&
                    project.Client != null &&
                    project.Client.UserId == userId);

            if (!projectExists)
                return BadRequest(new
                {
                    message = "The selected project does not belong to this client."
                });
        }

        var invoice = new Invoice
        {
            InvoiceNumber = "INV-0",
            IssueDate = request.IssueDate,
            DueDate = request.DueDate,
            Status = request.Status,
            ClientId = request.ClientId,
            ProjectId = request.ProjectId,
            Items = request.Items.Select(item => new InvoiceItem
            {
                Description = item.Description,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };

        invoice.Total = invoice.Items.Sum(item =>
            item.Quantity * item.UnitPrice);

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        invoice.InvoiceNumber = $"INV-{1000 + invoice.Id}";

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetInvoice),
            new { id = invoice.Id },
            MapInvoice(invoice));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateInvoice(
        int id,
        InvoiceRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (request.DueDate.Date < request.IssueDate.Date)
            return BadRequest(new
            {
                message = "The due date cannot be before the issue date."
            });

        var invoice = await _context.Invoices
            .Include(invoice => invoice.Items)
            .FirstOrDefaultAsync(invoice =>
                invoice.Id == id &&
                invoice.Client != null &&
                invoice.Client.UserId == userId);

        if (invoice == null)
            return NotFound();

        var clientExists = await _context.Clients
            .AnyAsync(client =>
                client.Id == request.ClientId &&
                client.UserId == userId);

        if (!clientExists)
            return BadRequest(new
            {
                message = "The selected client was not found."
            });

        if (request.ProjectId.HasValue)
        {
            var projectExists = await _context.Projects
                .AnyAsync(project =>
                    project.Id == request.ProjectId.Value &&
                    project.ClientId == request.ClientId &&
                    project.Client != null &&
                    project.Client.UserId == userId);

            if (!projectExists)
                return BadRequest(new
                {
                    message = "The selected project does not belong to this client."
                });
        }

        invoice.IssueDate = request.IssueDate;
        invoice.DueDate = request.DueDate;
        invoice.Status = request.Status;
        invoice.ClientId = request.ClientId;
        invoice.ProjectId = request.ProjectId;

        invoice.Items.Clear();

        foreach (var item in request.Items)
        {
            invoice.Items.Add(new InvoiceItem
            {
                Description = item.Description,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            });
        }

        invoice.Total = invoice.Items.Sum(item =>
            item.Quantity * item.UnitPrice);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteInvoice(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var invoice = await _context.Invoices
            .FirstOrDefaultAsync(invoice =>
                invoice.Id == id &&
                invoice.Client != null &&
                invoice.Client.UserId == userId);

        if (invoice == null)
            return NotFound();

        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static InvoiceResponse MapInvoice(Invoice invoice)
    {
        return new InvoiceResponse
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            IssueDate = invoice.IssueDate,
            DueDate = invoice.DueDate,
            Status = invoice.Status,
            Total = invoice.Total,
            ClientId = invoice.ClientId,
            ProjectId = invoice.ProjectId,
            Items = invoice.Items.Select(item => new InvoiceItemResponse
            {
                Id = item.Id,
                Description = item.Description,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList()
        };
    }
}