using System.ComponentModel.DataAnnotations;

namespace ParcelDelivery.Common;

public class ReconcileCodReq
{
    [Required, MinLength(1, ErrorMessage = "Cần chọn ít nhất 1 vận đơn để đối soát.")]
    public List<int> ParcelIds { get; set; } = new();
}