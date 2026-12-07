using System.ComponentModel.DataAnnotations;

namespace Papertrail.Data.Models;

public class InvoiceItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public int InvoiceId { get; set; }

    public Invoice? Invoice { get; set; }
}