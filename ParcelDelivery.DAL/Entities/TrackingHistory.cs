using System.ComponentModel.DataAnnotations;
using ParcelDelivery.Common;

namespace ParcelDelivery.DAL.Entities;

public class TrackingHistory
{
    public int Id { get; set; }

    public int ParcelId { get; set; }
    public Parcel Parcel { get; set; } = null!;

    public int UpdatedByUserId { get; set; }
    public User UpdatedByUser { get; set; } = null!;

    public ParcelStatus Status { get; set; }

    [MaxLength(150)]
    public string? Location { get; set; }

    [MaxLength(255)]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}