using System.ComponentModel.DataAnnotations;
using WarehouseErp.Api.Domain.Constants;

namespace WarehouseErp.Api.Domain.Entities;

public class Shipment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(40)]
    public string TrackingNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(40)]
    public string OrderReference { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string RecipientName { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string DestinationAddress { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string AssignedCourierId { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = ShipmentStatus.ReadyForPickup;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<CourierLocation> Locations { get; set; } = new List<CourierLocation>();
}
