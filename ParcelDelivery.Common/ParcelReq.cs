using System.ComponentModel.DataAnnotations;

namespace ParcelDelivery.Common;

public class CreateParcelReq
{
    [Required] public string SenderName { get; set; } = string.Empty;
    [Required] public string SenderPhone { get; set; } = string.Empty;
    [Required] public string SenderAddress { get; set; } = string.Empty;

    [Required] public string ReceiverName { get; set; } = string.Empty;
    [Required] public string ReceiverPhone { get; set; } = string.Empty;
    [Required] public string ReceiverAddress { get; set; } = string.Empty;

    public string? Description { get; set; }
    [Range(0.01, 10000)] public decimal WeightKg { get; set; }
    [Range(0, 100000000)] public decimal ShippingFee { get; set; }
    [Range(0, 500000000)] public decimal CodAmount { get; set; }
}

public class UpdateParcelReq
{
    [Required] public string ReceiverName { get; set; } = string.Empty;
    [Required] public string ReceiverPhone { get; set; } = string.Empty;
    [Required] public string ReceiverAddress { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Range(0.01, 10000)] public decimal WeightKg { get; set; }
    [Range(0, 100000000)] public decimal ShippingFee { get; set; }
    [Range(0, 500000000)] public decimal CodAmount { get; set; }
}

public class AssignShipperReq
{
    [Required] public int ParcelId { get; set; }
    [Required] public int ShipperId { get; set; }
}

public class UpdateStatusReq
{
    [Required] public ParcelStatus NewStatus { get; set; }
    public string? Location { get; set; }
    public string? Note { get; set; }
}

public class FailDeliveryReq
{
    // Chỉ nhận Failed hoặc Returned
    [Required] public ParcelStatus Status { get; set; } = ParcelStatus.Failed;
    [Required] public string Reason { get; set; } = string.Empty;
    public string? Location { get; set; }
}