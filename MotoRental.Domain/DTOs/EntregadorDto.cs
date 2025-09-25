using MotoRental.Domain.Enums;

namespace MotoRental.Domain.DTOs;

public class EntregadorDto
{
    public string Identificador { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public string NumeroCnh { get; set; } = string.Empty;
    public TipoCnh TipoCnh { get; set; }
    public string? ImagemCnh { get; set; }
}

public class CreateEntregadorDto
{
    public string Identificador { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public string NumeroCnh { get; set; } = string.Empty;
    public TipoCnh TipoCnh { get; set; }
    public string? ImagemCnh { get; set; }
}

public class UpdateEntregadorCnhDto
{
    public string ImagemCnh { get; set; } = string.Empty;
}
