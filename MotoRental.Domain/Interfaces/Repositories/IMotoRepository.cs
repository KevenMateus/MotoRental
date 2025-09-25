using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Interfaces.Repositories;

public interface IMotoRepository
{
    Task<Moto?> GetByIdAsync(string id);
    Task<Moto?> GetByPlateAsync(string plate);
    Task<IEnumerable<Moto>> GetAllAsync();
    Task<IEnumerable<Moto>> GetByPlateFilterAsync(string plate);
    Task<Moto> CreateAsync(Moto moto);
    Task<Moto> UpdateAsync(Moto moto);
    Task DeleteAsync(string id);
    Task<bool> PlateExistsAsync(string plate);
    Task<bool> HasActiveRentalsAsync(string motoId);
}
