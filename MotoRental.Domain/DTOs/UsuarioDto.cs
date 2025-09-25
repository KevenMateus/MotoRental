using MotoRental.Domain.Enums;

namespace MotoRental.Domain.DTOs;

public class UsuarioDto
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public TipoUsuario Tipo { get; set; }
    public bool Ativo { get; set; }
    public DateTime UltimoLogin { get; set; }
    public DateTime CriadoEm { get; set; }
}

public class CreateUsuarioDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public TipoUsuario Tipo { get; set; }
}

public class UpdateUsuarioDto
{
    public string? Email { get; set; }
    public bool? Ativo { get; set; }
}
