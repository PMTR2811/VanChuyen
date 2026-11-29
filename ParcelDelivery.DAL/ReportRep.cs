using Microsoft.EntityFrameworkCore;
using ParcelDelivery.Common;
using ParcelDelivery.DAL.Entities;

namespace ParcelDelivery.DAL;

public class ReportRep
{
    private readonly AppDbContext _context;

    public ReportRep(AppDbContext context)
    {
        _context = context;
    }

    // Lấy các đơn đã giao thành công & Shipper đang giữ tiền COD (Collected)
    public async Task<List<Parcel>> GetCodPendingParcelsAsync()
    {
        return await _context.Parcels
            .Include(p => p.Assignments.Where(a => a.IsActive))
                .ThenInclude(a => a.Shipper)
            .Where(p => p.CodStatus == CodStatus.Collected)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync();
    }

    // Cập nhật hàng loạt đơn từ Collected sang Reconciled
    public async Task<int> ReconcileCodAsync(List<int> parcelIds)
    {
        var parcels = await _context.Parcels
            .Where(p => parcelIds.Contains(p.Id) && p.CodStatus == CodStatus.Collected)
            .ToListAsync();

        foreach (var p in parcels)
        {
            p.CodStatus = CodStatus.Reconciled;
        }

        await _context.SaveChangesAsync();
        return parcels.Count;
    }

    // Lấy danh sách đơn theo khoảng thời gian để thống kê
    public async Task<List<Parcel>> GetParcelsByDateRangeAsync(DateTime? fromDate, DateTime? toDate)
    {
        var query = _context.Parcels.AsQueryable();

        if (fromDate.HasValue)
        {
            var startUtc = DateTime.SpecifyKind(fromDate.Value.Date, DateTimeKind.Utc);
            query = query.Where(p => p.CreatedAt >= startUtc);
        }

        if (toDate.HasValue)
        {
            var endUtc = DateTime.SpecifyKind(toDate.Value.Date.AddDays(1), DateTimeKind.Utc);
            query = query.Where(p => p.CreatedAt < endUtc);
        }

        return await query.ToListAsync();
    }
}