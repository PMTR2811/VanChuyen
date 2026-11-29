using Microsoft.EntityFrameworkCore;
using ParcelDelivery.Common;
using ParcelDelivery.DAL.Entities;

namespace ParcelDelivery.DAL;

public class UserRep
{
    private readonly AppDbContext _context;

    public UserRep(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<List<User>> GetActiveShippersAsync()
    {
        return await _context.Users
            .Where(u => u.Role == UserRole.Shipper && u.IsActive)
            .OrderBy(u => u.FullName)
            .ToListAsync();
    }
}