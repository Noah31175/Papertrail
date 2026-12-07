using System.ComponentModel.DataAnnotations;

namespace Papertrail.Data.Models;

public class Invoice
{
    public int Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Draft";
    public decimal Total { get; set; }

    public int ClientId { get; set; }

    public Client? Client { get; set; }

    public int? ProjectId { get; set; }

    public Project? Project { get; set; }

    public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}