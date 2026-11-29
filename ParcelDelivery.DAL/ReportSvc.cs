using ParcelDelivery.Common;
using ParcelDelivery.DAL;

namespace ParcelDelivery.BLL;

public class ReportSvc
{
    private readonly ReportRep _reportRep;

    public ReportSvc(ReportRep reportRep)
    {
        _reportRep = reportRep;
    }

    public async Task<SingleRsp> GetCodPendingAsync()
    {
        var rsp = new SingleRsp();
        var parcels = await _reportRep.GetCodPendingParcelsAsync();

        // Gom nhóm công nợ COD theo từng Shipper bằng LINQ GroupBy
        var groupedByShipper = parcels
            .GroupBy(p =>
            {
                var shipper = p.Assignments.FirstOrDefault()?.Shipper;
                return new
                {
                    ShipperId = shipper?.Id ?? 0,
                    ShipperName = shipper?.FullName ?? "Chưa xác định",
                    ShipperPhone = shipper?.Phone ?? ""
                };
            })
            .Select(g => new
            {
                g.Key.ShipperId,
                g.Key.ShipperName,
                g.Key.ShipperPhone,
                TotalParcels = g.Count(),
                TotalCodAmount = g.Sum(x => x.CodAmount),
                Parcels = g.Select(x => new { x.Id, x.TrackingCode, x.CodAmount })
            })
            .ToList();

        rsp.Data = new
        {
            GrandTotalCodPending = parcels.Sum(p => p.CodAmount),
            Shippers = groupedByShipper
        };
        return rsp;
    }

    public async Task<SingleRsp> ReconcileCodAsync(ReconcileCodReq req)
    {
        var rsp = new SingleRsp();

        var updatedCount = await _reportRep.ReconcileCodAsync(req.ParcelIds);
        if (updatedCount == 0)
        {
            rsp.SetError("Không có vận đơn nào hợp lệ để đối soát (chỉ đối soát được đơn có trạng thái COD là Collected).");
            return rsp;
        }

        rsp.Message = $"Đã đối soát thành công {updatedCount} vận đơn.";
        rsp.Data = new { ReconciledCount = updatedCount };
        return rsp;
    }

    public async Task<SingleRsp> GetDeliverySummaryAsync(DateTime? fromDate, DateTime? toDate)
    {
        var rsp = new SingleRsp();
        var parcels = await _reportRep.GetParcelsByDateRangeAsync(fromDate, toDate);

        int total = parcels.Count;
        int delivered = parcels.Count(p => p.CurrentStatus == ParcelStatus.Delivered);
        int failed = parcels.Count(p => p.CurrentStatus == ParcelStatus.Failed);
        int returned = parcels.Count(p => p.CurrentStatus == ParcelStatus.Returned);
        int inProgress = total - delivered - failed - returned;

        rsp.Data = new
        {
            TotalParcels = total,
            DeliveredCount = delivered,
            FailedCount = failed,
            ReturnedCount = returned,
            InProgressCount = inProgress,
            SuccessRatePercent = total > 0 ? Math.Round((double)delivered / total * 100, 2) : 0,
            ReturnRatePercent = total > 0 ? Math.Round((double)returned / total * 100, 2) : 0
        };
        return rsp;
    }

    public async Task<SingleRsp> GetRevenueAsync(DateTime? fromDate, DateTime? toDate)
    {
        var rsp = new SingleRsp();
        var parcels = await _reportRep.GetParcelsByDateRangeAsync(fromDate, toDate);

        rsp.Data = new
        {
            TotalShippingFeeRevenue = parcels
                .Where(p => p.CurrentStatus != ParcelStatus.Returned)
                .Sum(p => p.ShippingFee),
            CodPendingCollection = parcels
                .Where(p => p.CodStatus == CodStatus.Pending)
                .Sum(p => p.CodAmount),
            CodHeldByShippers = parcels
                .Where(p => p.CodStatus == CodStatus.Collected)
                .Sum(p => p.CodAmount),
            CodReconciled = parcels
                .Where(p => p.CodStatus == CodStatus.Reconciled)
                .Sum(p => p.CodAmount)
        };
        return rsp;
    }
}