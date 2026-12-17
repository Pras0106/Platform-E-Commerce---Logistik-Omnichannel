using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseErp.Api.Domain.Entities;

public class CourierLocation
{
    public long Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string CourierId { get; set; } = string.Empty;

    public Guid ShipmentId { get; set; }
    public Shipment? Shipment { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal Latitude { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal Longitude { get; set; }

    public DateTimeOffset RecordedAt { get; set; } = DateTimeOffset.UtcNow;
}
