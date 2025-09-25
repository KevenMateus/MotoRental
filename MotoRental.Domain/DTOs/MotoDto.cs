namespace MotoRental.Domain.DTOs;

public class MotoDto
{
    public string Identificador { get; set; } = string.Empty;
    public int Ano { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public string Placa { get; set; } = string.Empty;
}

public class CreateMotoDto
{
    public string Identificador { get; set; } = string.Empty;
    public int Ano { get; set; }
    public string Modelo { get; set; } = string.Empty;
    public string Placa { get; set; } = string.Empty;
}

public class UpdateMotoPlateDto
{
    public string Placa { get; set; } = string.Empty;
}
