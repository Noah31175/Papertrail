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
public class PaymentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PaymentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaymentResponse>>> GetPayments()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var payments = await _context.Payments
            .AsNoTracking()
            .Where(payment =>
                payment.Invoice != null &&
                payment.Invoice.Client != null &&
                payment.Invoice.Client.UserId == userId)
            .OrderByDescending(payment => payment.PaymentDate)
            .Select(payment => new PaymentResponse
            {
                Id = payment.Id,
                InvoiceId = payment.InvoiceId,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                Notes = payment.Notes
            })
            .ToListAsync();

        return Ok(payments);
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponse>> CreatePayment(
        PaymentRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var invoice = await _context.Invoices
            .Include(invoice => invoice.Payments)
            .FirstOrDefaultAsync(invoice =>
                invoice.Id == request.InvoiceId &&
                invoice.Client != null &&
                invoice.Client.UserId == userId);

        if (invoice == null)
            return NotFound(new { message = "Invoice not found." });

        if (invoice.Status == "Draft")
            return BadRequest(new
            {
                message = "Payments cannot be recorded for draft invoices."
            });

        var amount = decimal.Round(
            request.Amount, 2, MidpointRounding.AwayFromZero);

        var totalPaid = invoice.Payments.Sum(payment => payment.Amount);
        var balance = invoice.Total - totalPaid;

        if (amount <= 0)
            return BadRequest(new { message = "Payment amount must be greater than zero." });

        if (amount > balance)
            return BadRequest(new
            {
                message = "Payment cannot exceed the remaining invoice balance."
            });

        var payment = new Payment
        {
            InvoiceId = invoice.Id,
            Amount = amount,
            PaymentDate = request.PaymentDate,
            PaymentMethod = request.PaymentMethod,
            Notes = request.Notes
        };

        _context.Payments.Add(payment);

        UpdateInvoiceStatus(invoice, totalPaid + amount);

        await _context.SaveChangesAsync();

        var response = new PaymentResponse
        {
            Id = payment.Id,
            InvoiceId = payment.InvoiceId,
            Amount = payment.Amount,
            PaymentDate = payment.PaymentDate,
            PaymentMethod = payment.PaymentMethod,
            Notes = payment.Notes
        };

        return CreatedAtAction(
            nameof(GetPayments),
            response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePayment(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var payment = await _context.Payments
            .FirstOrDefaultAsync(payment =>
                payment.Id == id &&
                payment.Invoice != null &&
                payment.Invoice.Client != null &&
                payment.Invoice.Client.UserId == userId);

        if (payment == null)
            return NotFound();

        var invoice = await _context.Invoices
            .Include(invoice => invoice.Payments)
            .FirstOrDefaultAsync(invoice =>
                invoice.Id == payment.InvoiceId &&
                invoice.Client != null &&
                invoice.Client.UserId == userId);

        if (invoice == null)
            return NotFound();

        var remainingPaid = invoice.Payments
            .Where(existingPayment => existingPayment.Id != payment.Id)
            .Sum(existingPayment => existingPayment.Amount);

        _context.Payments.Remove(payment);

        UpdateInvoiceStatus(invoice, remainingPaid);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static void UpdateInvoiceStatus(
        Invoice invoice,
        decimal totalPaid)
    {
        var balance = invoice.Total - totalPaid;

        if (balance <= 0)
        {
            invoice.Status = "Paid";
        }
        else if (invoice.DueDate.Date < DateTime.Today)
        {
            invoice.Status = "Overdue";
        }
        else
        {
            invoice.Status = "Unpaid";
        }
    }
}