using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Interfaces.Repositories;

public interface ILocacaoRepository
{
    Task<Locacao?> GetByIdAsync(string id);
    Task<IEnumerable<Locacao>> GetAllAsync();
    Task<IEnumerable<Locacao>> GetByEntregadorIdAsync(string entregadorId);
    Task<IEnumerable<Locacao>> GetByMotoIdAsync(string motoId);
    Task<Locacao> CreateAsync(Locacao locacao);
    Task<Locacao> UpdateAsync(Locacao locacao);
    Task DeleteAsync(string id);
    Task<bool> HasActiveRentalAsync(string entregadorId);
    Task<bool> IsMotoRentedAsync(string motoId);
}
