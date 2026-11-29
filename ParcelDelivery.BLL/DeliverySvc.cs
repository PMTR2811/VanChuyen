using ParcelDelivery.Common;
using ParcelDelivery.DAL;
using ParcelDelivery.DAL.Entities;

namespace ParcelDelivery.BLL;

public class DeliverySvc
{
    private readonly ParcelRep _parcelRep;

    public DeliverySvc(ParcelRep parcelRep)
    {
        _parcelRep = parcelRep;
    }

    public async Task<SingleRsp> AssignShipperAsync(AssignShipperReq req)
    {
        var rsp = new SingleRsp();

        var parcel = await _parcelRep.GetByIdAsync(req.ParcelId);
        if (parcel == null)
        {
            rsp.SetError("Không tìm thấy vận đơn.");
            return rsp;
        }

        if (parcel.CurrentStatus == ParcelStatus.Delivered || parcel.CurrentStatus == ParcelStatus.Returned)
        {
            rsp.SetError("Không thể phân công vận đơn đã hoàn tất hoặc đã hoàn hàng.");
            return rsp;
        }

        var shipper = await _parcelRep.GetShipperByIdAsync(req.ShipperId);
        if (shipper == null)
        {
            rsp.SetError("Nhân viên giao hàng không tồn tại hoặc đã bị khóa.");
            return rsp;
        }

        await _parcelRep.AssignShipperAsync(req.ParcelId, req.ShipperId);

        rsp.Message = $"Đã phân công vận đơn {parcel.TrackingCode} cho shipper {shipper.FullName}.";
        return rsp;
    }

    public async Task<SingleRsp> GetMyTasksAsync(int shipperId)
    {
        var rsp = new SingleRsp();
        var tasks = await _parcelRep.GetTasksByShipperAsync(shipperId);

        rsp.Data = tasks.Select(p => new
        {
            p.Id,
            p.TrackingCode,
            p.ReceiverName,
            p.ReceiverPhone,
            p.ReceiverAddress,
            p.CodAmount,
            CurrentStatus = p.CurrentStatus.ToString()
        });
        return rsp;
    }

    public async Task<SingleRsp> UpdateStatusAsync(int parcelId, UpdateStatusReq req, int userId)
    {
        var rsp = new SingleRsp();
        var parcel = await _parcelRep.GetByIdAsync(parcelId);

        if (parcel == null)
        {
            rsp.SetError("Không tìm thấy vận đơn.");
            return rsp;
        }

        if (parcel.CurrentStatus == ParcelStatus.Delivered || parcel.CurrentStatus == ParcelStatus.Returned)
        {
            rsp.SetError("Vận đơn đã kết thúc quy trình giao nhận, không thể cập nhật thêm.");
            return rsp;
        }

        if (req.NewStatus == ParcelStatus.Failed || req.NewStatus == ParcelStatus.Returned)
        {
            rsp.SetError("Vui lòng sử dụng API báo giao thất bại/hoàn hàng (/fail) để ghi nhận lý do.");
            return rsp;
        }

        parcel.CurrentStatus = req.NewStatus;

        // Nếu giao thành công và có tiền thu hộ -> Shipper đã thu tiền (Collected)
        if (req.NewStatus == ParcelStatus.Delivered && parcel.CodAmount > 0)
        {
            parcel.CodStatus = CodStatus.Collected;
        }

        var history = new TrackingHistory
        {
            ParcelId = parcel.Id,
            UpdatedByUserId = userId,
            Status = req.NewStatus,
            Location = req.Location,
            Note = req.Note
        };

        await _parcelRep.UpdateStatusWithHistoryAsync(parcel, history);

        rsp.Message = $"Đã cập nhật trạng thái vận đơn sang {req.NewStatus}.";
        return rsp;
    }

    public async Task<SingleRsp> ReportFailureAsync(int parcelId, FailDeliveryReq req, int userId)
    {
        var rsp = new SingleRsp();
        var parcel = await _parcelRep.GetByIdAsync(parcelId);

        if (parcel == null)
        {
            rsp.SetError("Không tìm thấy vận đơn.");
            return rsp;
        }

        if (req.Status != ParcelStatus.Failed && req.Status != ParcelStatus.Returned)
        {
            rsp.SetError("Trạng thái chỉ được phép là Failed (Thất bại) hoặc Returned (Hoàn hàng).");
            return rsp;
        }

        parcel.CurrentStatus = req.Status;

        // Nếu hoàn hàng thì hủy trạng thái thu hộ COD
        if (req.Status == ParcelStatus.Returned)
        {
            parcel.CodStatus = CodStatus.None;
        }

        var history = new TrackingHistory
        {
            ParcelId = parcel.Id,
            UpdatedByUserId = userId,
            Status = req.Status,
            Location = req.Location,
            Note = req.Reason
        };

        await _parcelRep.UpdateStatusWithHistoryAsync(parcel, history);

        rsp.Message = $"Đã ghi nhận trạng thái {req.Status} cho vận đơn {parcel.TrackingCode}.";
        return rsp;
    }
}