using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Interfaces.Repositories;

public interface IMotoNotificationRepository
{
    Task<MotoNotification?> GetByIdAsync(string id);
    Task<IEnumerable<MotoNotification>> GetAllAsync();
    Task<IEnumerable<MotoNotification>> GetByMotoIdAsync(string motoId);
    Task<MotoNotification> CreateAsync(MotoNotification notification);
    Task DeleteAsync(string id);
}
