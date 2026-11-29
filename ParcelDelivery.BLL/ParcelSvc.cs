using ParcelDelivery.Common;
using ParcelDelivery.DAL;
using ParcelDelivery.DAL.Entities;

namespace ParcelDelivery.BLL;

public class ParcelSvc
{
    private readonly ParcelRep _parcelRep;

    public ParcelSvc(ParcelRep parcelRep)
    {
        _parcelRep = parcelRep;
    }

    public async Task<SingleRsp> CreateAsync(CreateParcelReq req, int createdByUserId)
    {
        var rsp = new SingleRsp();

        // Tự động sinh mã vận đơn duy nhất: VN + Ngày + 4 ký tự ngẫu nhiên
        var trackingCode = $"VN{DateTime.UtcNow:yyyyMMdd}{Guid.NewGuid().ToString("N")[..4].ToUpper()}";

        var parcel = new Parcel
        {
            TrackingCode = trackingCode,
            SenderName = req.SenderName,
            SenderPhone = req.SenderPhone,
            SenderAddress = req.SenderAddress,
            ReceiverName = req.ReceiverName,
            ReceiverPhone = req.ReceiverPhone,
            ReceiverAddress = req.ReceiverAddress,
            Description = req.Description,
            WeightKg = req.WeightKg,
            ShippingFee = req.ShippingFee,
            CodAmount = req.CodAmount,
            CodStatus = req.CodAmount > 0 ? CodStatus.Pending : CodStatus.None,
            CurrentStatus = ParcelStatus.Created
        };

        var history = new TrackingHistory
        {
            UpdatedByUserId = createdByUserId,
            Status = ParcelStatus.Created,
            Location = "Bưu cục tiếp nhận",
            Note = "Vận đơn mới được tạo"
        };

        await _parcelRep.CreateAsync(parcel, history);

        rsp.Message = "Tạo vận đơn thành công.";
        rsp.Data = new { parcel.Id, parcel.TrackingCode, Status = parcel.CurrentStatus.ToString() };
        return rsp;
    }

    public async Task<SingleRsp> GetAllAsync(ParcelStatus? status, CodStatus? codStatus)
    {
        var rsp = new SingleRsp();
        var list = await _parcelRep.GetAllAsync(status, codStatus);

        rsp.Data = list.Select(p => new
        {
            p.Id,
            p.TrackingCode,
            p.SenderName,
            p.ReceiverName,
            p.ReceiverPhone,
            p.WeightKg,
            p.ShippingFee,
            p.CodAmount,
            CodStatus = p.CodStatus.ToString(),
            CurrentStatus = p.CurrentStatus.ToString(),
            p.CreatedAt
        });
        return rsp;
    }

    public async Task<SingleRsp> GetByIdAsync(int id)
    {
        var rsp = new SingleRsp();
        var parcel = await _parcelRep.GetByIdAsync(id);

        if (parcel == null)
        {
            rsp.SetError("Không tìm thấy vận đơn.");
            return rsp;
        }

        var activeShipper = parcel.Assignments.FirstOrDefault()?.Shipper;

        rsp.Data = new
        {
            parcel.Id,
            parcel.TrackingCode,
            parcel.SenderName,
            parcel.SenderPhone,
            parcel.SenderAddress,
            parcel.ReceiverName,
            parcel.ReceiverPhone,
            parcel.ReceiverAddress,
            parcel.Description,
            parcel.WeightKg,
            parcel.ShippingFee,
            parcel.CodAmount,
            CodStatus = parcel.CodStatus.ToString(),
            CurrentStatus = parcel.CurrentStatus.ToString(),
            AssignedShipper = activeShipper == null ? null : new { activeShipper.Id, activeShipper.FullName, activeShipper.Phone },
            Histories = parcel.TrackingHistories.Select(h => new
            {
                Status = h.Status.ToString(),
                h.Location,
                h.Note,
                h.CreatedAt
            })
        };
        return rsp;
    }

    public async Task<SingleRsp> UpdateAsync(int id, UpdateParcelReq req)
    {
        var rsp = new SingleRsp();
        var parcel = await _parcelRep.GetByIdAsync(id);

        if (parcel == null)
        {
            rsp.SetError("Không tìm thấy vận đơn.");
            return rsp;
        }

        if (parcel.CurrentStatus != ParcelStatus.Created)
        {
            rsp.SetError("Chỉ được phép sửa thông tin vận đơn khi đang ở trạng thái Mới tạo (Created).");
            return rsp;
        }

        parcel.ReceiverName = req.ReceiverName;
        parcel.ReceiverPhone = req.ReceiverPhone;
        parcel.ReceiverAddress = req.ReceiverAddress;
        parcel.Description = req.Description;
        parcel.WeightKg = req.WeightKg;
        parcel.ShippingFee = req.ShippingFee;
        parcel.CodAmount = req.CodAmount;
        parcel.CodStatus = req.CodAmount > 0 ? CodStatus.Pending : CodStatus.None;

        await _parcelRep.UpdateAsync(parcel);
        rsp.Message = "Cập nhật vận đơn thành công.";
        return rsp;
    }

    public async Task<SingleRsp> TrackByCodeAsync(string trackingCode)
    {
        var rsp = new SingleRsp();
        var parcel = await _parcelRep.GetByTrackingCodeAsync(trackingCode);

        if (parcel == null)
        {
            rsp.SetError("Mã vận đơn không tồn tại.");
            return rsp;
        }

        rsp.Data = new
        {
            parcel.TrackingCode,
            parcel.SenderName,
            parcel.ReceiverName,
            CurrentStatus = parcel.CurrentStatus.ToString(),
            parcel.CreatedAt,
            Timeline = parcel.TrackingHistories.Select(h => new
            {
                Status = h.Status.ToString(),
                h.Location,
                h.Note,
                h.CreatedAt
            })
        };
        return rsp;
    }
}