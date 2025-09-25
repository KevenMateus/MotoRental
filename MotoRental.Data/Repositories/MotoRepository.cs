using Microsoft.EntityFrameworkCore;
using MotoRental.Data.Context;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Interfaces.Repositories;

namespace MotoRental.Data.Repositories;

public class MotoRepository : IMotoRepository
{
    private readonly MotoRentalContext _context;

    public MotoRepository(MotoRentalContext context)
    {
        _context = context;
    }

    public async Task<Moto?> GetByIdAsync(string id)
    {
        return await _context.Motos
            .Where(m => m.Id == id && m.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<Moto?> GetByPlateAsync(string plate)
    {
        return await _context.Motos
            .Where(m => m.Placa == plate && m.IsActive)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Moto>> GetAllAsync()
    {
        return await _context.Motos
            .Where(m => m.IsActive)
            .ToListAsync();
    }

    public async Task<IEnumerable<Moto>> GetByPlateFilterAsync(string plate)
    {
        return await _context.Motos
            .Where(m => m.IsActive && m.Placa.Contains(plate))
            .ToListAsync();
    }

    public async Task<Moto> CreateAsync(Moto moto)
    {
        _context.Motos.Add(moto);
        await _context.SaveChangesAsync();
        return moto;
    }

    public async Task<Moto> UpdateAsync(Moto moto)
    {
        moto.Update();
        _context.Motos.Update(moto);
        await _context.SaveChangesAsync();
        return moto;
    }

    public async Task DeleteAsync(string id)
    {
        var moto = await GetByIdAsync(id);
        if (moto != null)
        {
            moto.Deactivate();
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> PlateExistsAsync(string plate)
    {
        return await _context.Motos
            .AnyAsync(m => m.Placa == plate && m.IsActive);
    }

    public async Task<bool> HasActiveRentalsAsync(string motoId)
    {
        return await _context.Locacoes
            .AnyAsync(l => l.MotoId == motoId && l.IsActive && l.DataDevolucao == null);
    }
}
