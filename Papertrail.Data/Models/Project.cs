using System.ComponentModel.DataAnnotations;

namespace Papertrail.Data.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime DueDate { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Pending";

    public int ClientId { get; set; }

    public Client? Client { get; set; }

    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}