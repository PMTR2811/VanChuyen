using Microsoft.EntityFrameworkCore;
using ParcelDelivery.Common;
using ParcelDelivery.DAL.Entities;

namespace ParcelDelivery.DAL;

public class ParcelRep
{
    private readonly AppDbContext _context;

    public ParcelRep(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Parcel> CreateAsync(Parcel parcel, TrackingHistory initialHistory)
    {
        _context.Parcels.Add(parcel);
        parcel.TrackingHistories.Add(initialHistory);
        await _context.SaveChangesAsync();
        return parcel;
    }

    public async Task<List<Parcel>> GetAllAsync(ParcelStatus? status, CodStatus? codStatus)
    {
        var query = _context.Parcels.AsQueryable();

        if (status.HasValue)
            query = query.Where(p => p.CurrentStatus == status.Value);

        if (codStatus.HasValue)
            query = query.Where(p => p.CodStatus == codStatus.Value);

        return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
    }

    public async Task<Parcel?> GetByIdAsync(int id)
    {
        return await _context.Parcels
            .Include(p => p.Assignments.Where(a => a.IsActive))
                .ThenInclude(a => a.Shipper)
            .Include(p => p.TrackingHistories.OrderByDescending(t => t.CreatedAt))
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Parcel?> GetByTrackingCodeAsync(string trackingCode)
    {
        return await _context.Parcels
            .Include(p => p.TrackingHistories.OrderByDescending(t => t.CreatedAt))
            .FirstOrDefaultAsync(p => p.TrackingCode == trackingCode);
    }

    public async Task UpdateAsync(Parcel parcel)
    {
        _context.Parcels.Update(parcel);
        await _context.SaveChangesAsync();
    }

    public async Task<User?> GetShipperByIdAsync(int shipperId)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == shipperId && u.Role == UserRole.Shipper && u.IsActive);
    }

    public async Task AssignShipperAsync(int parcelId, int shipperId)
    {
        // Tắt phân công cũ nếu đơn hàng từng được giao cho shipper khác
        var oldAssignments = await _context.DeliveryAssignments
            .Where(a => a.ParcelId == parcelId && a.IsActive)
            .ToListAsync();

        foreach (var old in oldAssignments)
            old.IsActive = false;

        _context.DeliveryAssignments.Add(new DeliveryAssignment
        {
            ParcelId = parcelId,
            ShipperId = shipperId,
            IsActive = true
        });

        await _context.SaveChangesAsync();
    }

    public async Task<List<Parcel>> GetTasksByShipperAsync(int shipperId)
    {
        return await _context.DeliveryAssignments
            .Where(a => a.ShipperId == shipperId && a.IsActive)
            .Include(a => a.Parcel)
            .Select(a => a.Parcel)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task UpdateStatusWithHistoryAsync(Parcel parcel, TrackingHistory history)
    {
        _context.Parcels.Update(parcel);
        _context.TrackingHistories.Add(history);
        await _context.SaveChangesAsync();
    }
}