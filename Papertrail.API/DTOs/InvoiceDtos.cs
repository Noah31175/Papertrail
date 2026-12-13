using System.ComponentModel.DataAnnotations;

namespace Papertrail.API.DTOs;

public class InvoiceItemRequest
{
    [Required]
    [StringLength(250)]
    public string Description { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999999")]
    public decimal Quantity { get; set; }

    [Range(typeof(decimal), "0", "999999999999")]
    public decimal UnitPrice { get; set; }
}

public class InvoiceRequest
{
    [Required]
    public DateTime IssueDate { get; set; }

    [Required]
    public DateTime DueDate { get; set; }

    [Required]
    [RegularExpression("^(Draft|Unpaid|Paid|Overdue)$")]
    public string Status { get; set; } = "Draft";

    [Range(1, int.MaxValue)]
    public int ClientId { get; set; }

    public int? ProjectId { get; set; }

    [Required]
    [MinLength(1)]
    public List<InvoiceItemRequest> Items { get; set; } = new();
}

public class InvoiceResponse
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public int ClientId { get; set; }
    public int? ProjectId { get; set; }
    public List<InvoiceItemResponse> Items { get; set; } = new();
}

public class InvoiceItemResponse
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}