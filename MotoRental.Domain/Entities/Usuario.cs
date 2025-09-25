using MotoRental.Domain.Enums;

namespace MotoRental.Domain.Entities;

public class Usuario : Entity
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public TipoUsuario Tipo { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime UltimoLogin { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; set; }

    protected Usuario() { }

    public Usuario(string username, string passwordHash, string email, TipoUsuario tipo)
    {
        Username = username;
        PasswordHash = passwordHash;
        Email = email;
        Tipo = tipo;
        Ativo = true;
        UltimoLogin = DateTime.UtcNow;
        CriadoEm = DateTime.UtcNow;
    }
}
