using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Interfaces.Repositories;

public interface IEntregadorRepository
{
    Task<Entregador?> GetByIdAsync(string id);
    Task<Entregador?> GetByCnpjAsync(string cnpj);
    Task<Entregador?> GetByNumeroCnhAsync(string numeroCnh);
    Task<IEnumerable<Entregador>> GetAllAsync();
    Task<Entregador> CreateAsync(Entregador entregador);
    Task<Entregador> UpdateAsync(Entregador entregador);
    Task DeleteAsync(string id);
    Task<bool> CnpjExistsAsync(string cnpj);
    Task<bool> NumeroCnhExistsAsync(string numeroCnh);
}
