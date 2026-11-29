using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ParcelDelivery.Common;

namespace ParcelDelivery.DAL.Entities;

public class Parcel
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string TrackingCode { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string SenderName { get; set; } = string.Empty;
    [Required, MaxLength(20)]
    public string SenderPhone { get; set; } = string.Empty;
    [Required, MaxLength(255)]
    public string SenderAddress { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string ReceiverName { get; set; } = string.Empty;
    [Required, MaxLength(20)]
    public string ReceiverPhone { get; set; } = string.Empty;
    [Required, MaxLength(255)]
    public string ReceiverAddress { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Description { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal WeightKg { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal ShippingFee { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal CodAmount { get; set; }

    public CodStatus CodStatus { get; set; } = CodStatus.None;

    public ParcelStatus CurrentStatus { get; set; } = ParcelStatus.Created;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<DeliveryAssignment> Assignments { get; set; } = new List<DeliveryAssignment>();
    public ICollection<TrackingHistory> TrackingHistories { get; set; } = new List<TrackingHistory>();
}