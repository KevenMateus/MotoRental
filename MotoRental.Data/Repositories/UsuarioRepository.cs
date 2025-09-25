using Microsoft.EntityFrameworkCore;
using MotoRental.Data.Context;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Interfaces.Repositories;

namespace MotoRental.Data.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly MotoRentalContext _context;

    public UsuarioRepository(MotoRentalContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> GetByUsernameAsync(string username)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Username == username && u.Ativo);
    }

    public async Task<Usuario?> GetByUsernameAndPasswordAsync(string username, string password)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == password && u.Ativo);
    }

    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email && u.Ativo);
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        return await _context.Usuarios
            .AnyAsync(u => u.Username == username);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Usuarios
            .AnyAsync(u => u.Email == email);
    }

    public async Task UpdateLastLoginAsync(string id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario != null)
        {
            usuario.UltimoLogin = DateTime.UtcNow;
            usuario.AtualizadoEm = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Usuario?> GetByIdAsync(string id)
    {
        return await _context.Usuarios.FindAsync(id);
    }

    public async Task<IEnumerable<Usuario>> GetAllAsync()
    {
        return await _context.Usuarios.ToListAsync();
    }

    public async Task<Usuario> CreateAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task<Usuario> UpdateAsync(Usuario usuario)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task DeleteAsync(string id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario != null)
        {
            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
