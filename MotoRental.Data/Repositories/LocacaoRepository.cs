using Microsoft.EntityFrameworkCore;
using MotoRental.Data.Context;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Interfaces.Repositories;

namespace MotoRental.Data.Repositories;

public class LocacaoRepository : ILocacaoRepository
{
    private readonly MotoRentalContext _context;

    public LocacaoRepository(MotoRentalContext context)
    {
        _context = context;
    }

    public async Task<Locacao?> GetByIdAsync(string id)
    {
        return await _context.Locacoes
            .Where(l => l.Id == id && l.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Locacao>> GetAllAsync()
    {
        return await _context.Locacoes
            .Where(l => l.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<Locacao>> GetByEntregadorIdAsync(string entregadorId)
    {
        return await _context.Locacoes
            .Where(l => l.EntregadorId == entregadorId && l.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<Locacao>> GetByMotoIdAsync(string motoId)
    {
        return await _context.Locacoes
            .Where(l => l.MotoId == motoId && l.IsActive)
            .ToListAsync();
    }

    public async Task<Locacao> CreateAsync(Locacao locacao)
    {
        _context.Locacoes.Add(locacao);
        await _context.SaveChangesAsync();
        return locacao;
    }

    public async Task<Locacao> UpdateAsync(Locacao locacao)
    {
        locacao.Update();
        _context.Locacoes.Update(locacao);
        await _context.SaveChangesAsync();
        return locacao;
    }

    public async Task DeleteAsync(string id)
    {
        var locacao = await GetByIdAsync(id);
        if (locacao != null)
        {
            locacao.Deactivate();
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> HasActiveRentalAsync(string entregadorId)
    {
        return await _context.Locacoes
            .AnyAsync(l => l.EntregadorId == entregadorId && l.IsActive && l.DataDevolucao == null);
    }

    public async Task<bool> IsMotoRentedAsync(string motoId)
    {
        return await _context.Locacoes
            .AnyAsync(l => l.MotoId == motoId && l.IsActive && l.DataDevolucao == null);
    }
}
