namespace ParcelDelivery.Common;

public enum UserRole
{
    Admin,
    Shipper
}

public enum ParcelStatus
{
    Created,        // Mới tạo
    PickedUp,       // Đã lấy hàng
    InWarehouse,    // Đã đến kho
    OutForDelivery, // Đang giao
    Delivered,      // Giao thành công
    Failed,         // Giao thất bại
    Returned        // Hoàn hàng
}

public enum CodStatus
{
    None,       // Không thu hộ (COD = 0)
    Pending,    // Chờ thu hộ
    Collected,  // Shipper đã thu tiền từ khách
    Reconciled  // Đã đối soát nộp tiền về công ty
}