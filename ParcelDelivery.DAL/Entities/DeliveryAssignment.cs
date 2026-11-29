namespace ParcelDelivery.DAL.Entities;

public class DeliveryAssignment
{
    public int Id { get; set; }

    public int ParcelId { get; set; }
    public Parcel Parcel { get; set; } = null!;

    public int ShipperId { get; set; }
    public User Shipper { get; set; } = null!;

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;
}