using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WarehouseErp.Api.Domain.Constants;

namespace WarehouseErp.Api.Domain.Entities;

public class B2bInvoice
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(40)]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string ClientCompanyName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? ExternalOrderRef { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SubTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TaxAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal GrandTotal { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = InvoiceStatus.Issued;

    public DateTimeOffset IssuedAt { get; set; } = DateTimeOffset.UtcNow;
}
