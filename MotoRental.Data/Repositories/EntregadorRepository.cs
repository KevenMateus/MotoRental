using Microsoft.EntityFrameworkCore;
using MotoRental.Data.Context;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Interfaces.Repositories;

namespace MotoRental.Data.Repositories;

public class EntregadorRepository : IEntregadorRepository
{
    private readonly MotoRentalContext _context;

    public EntregadorRepository(MotoRentalContext context)
    {
        _context = context;
    }

    public async Task<Entregador?> GetByIdAsync(string id)
    {
        return await _context.Entregadores
            .Where(e => e.Id == id && e.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<Entregador?> GetByCnpjAsync(string cnpj)
    {
        return await _context.Entregadores
            .Where(e => e.Cnpj == cnpj && e.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<Entregador?> GetByNumeroCnhAsync(string numeroCnh)
    {
        return await _context.Entregadores
            .Where(e => e.NumeroCnh == numeroCnh && e.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Entregador>> GetAllAsync()
    {
        return await _context.Entregadores
            .Where(e => e.IsActive)
            .ToListAsync();
    }

    public async Task<Entregador> CreateAsync(Entregador entregador)
    {
        _context.Entregadores.Add(entregador);
        await _context.SaveChangesAsync();
        return entregador;
    }

    public async Task<Entregador> UpdateAsync(Entregador entregador)
    {
        entregador.Update();
        _context.Entregadores.Update(entregador);
        await _context.SaveChangesAsync();
        return entregador;
    }

    public async Task DeleteAsync(string id)
    {
        var entregador = await GetByIdAsync(id);
        if (entregador != null)
        {
            entregador.Deactivate();
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> CnpjExistsAsync(string cnpj)
    {
        return await _context.Entregadores
            .AnyAsync(e => e.Cnpj == cnpj && e.IsActive);
    }

    public async Task<bool> NumeroCnhExistsAsync(string numeroCnh)
    {
        return await _context.Entregadores
            .AnyAsync(e => e.NumeroCnh == numeroCnh && e.IsActive);
    }
}
