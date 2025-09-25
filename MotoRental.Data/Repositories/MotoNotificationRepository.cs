using Microsoft.EntityFrameworkCore;
using MotoRental.Data.Context;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Interfaces.Repositories;

namespace MotoRental.Data.Repositories;

public class MotoNotificationRepository : IMotoNotificationRepository
{
    private readonly MotoRentalContext _context;

    public MotoNotificationRepository(MotoRentalContext context)
    {
        _context = context;
    }

    public async Task<MotoNotification?> GetByIdAsync(string id)
    {
        return await _context.MotoNotifications
            .Where(n => n.Id == id && n.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<MotoNotification>> GetAllAsync()
    {
        return await _context.MotoNotifications
            .Where(n => n.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<MotoNotification>> GetByMotoIdAsync(string motoId)
    {
        return await _context.MotoNotifications
            .Where(n => n.MotoId == motoId && n.IsActive)
            .ToListAsync();
    }

    public async Task<MotoNotification> CreateAsync(MotoNotification notification)
    {
        _context.MotoNotifications.Add(notification);
        await _context.SaveChangesAsync();
        return notification;
    }

    public async Task DeleteAsync(string id)
    {
        var notification = await GetByIdAsync(id);
        if (notification != null)
        {
            notification.Deactivate();
            await _context.SaveChangesAsync();
        }
    }
}
