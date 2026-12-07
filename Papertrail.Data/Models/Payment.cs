using System.ComponentModel.DataAnnotations;

namespace Papertrail.Data.Models;

public class Payment
{
    public int Id { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    [MaxLength(50)]
    public string? PaymentMethod { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public int InvoiceId { get; set; }

    public Invoice? Invoice { get; set; }
}