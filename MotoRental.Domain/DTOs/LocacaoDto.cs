namespace MotoRental.Domain.DTOs;

public class LocacaoDto
{
    public string Identificador { get; set; } = string.Empty;
    public decimal ValorDiaria { get; set; }
    public string EntregadorId { get; set; } = string.Empty;
    public string MotoId { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public DateTime DataTermino { get; set; }
    public DateTime DataPrevisaoTermino { get; set; }
    public DateTime? DataDevolucao { get; set; }
}

public class CreateLocacaoDto
{
    public string EntregadorId { get; set; } = string.Empty;
    public string MotoId { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public DateTime DataTermino { get; set; }
    public DateTime DataPrevisaoTermino { get; set; }
    public int Plano { get; set; }
}

public class UpdateLocacaoDevolucaoDto
{
    public DateTime DataDevolucao { get; set; }
}

public class LocacaoResponseDto
{
    public string Identificador { get; set; } = string.Empty;
    public decimal ValorDiaria { get; set; }
    public string EntregadorId { get; set; } = string.Empty;
    public string MotoId { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public DateTime DataTermino { get; set; }
    public DateTime DataPrevisaoTermino { get; set; }
    public DateTime? DataDevolucao { get; set; }
    public decimal? ValorTotal { get; set; }
    public decimal? ValorMulta { get; set; }
    public decimal? ValorAdicional { get; set; }
}
