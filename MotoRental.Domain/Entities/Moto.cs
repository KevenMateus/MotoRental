namespace MotoRental.Domain.Entities;

public class Moto : Entity
{
    public string Identificador { get; private set; } = string.Empty;
    public int Ano { get; private set; }
    public string Modelo { get; private set; } = string.Empty;
    public string Placa { get; private set; } = string.Empty;

    private Moto() { }

    public Moto(string identificador, int ano, string modelo, string placa)
    {
        Identificador = identificador;
        Ano = ano;
        Modelo = modelo;
        Placa = placa;
    }

    public void UpdatePlate(string newPlate)
    {
        if (string.IsNullOrWhiteSpace(newPlate))
            throw new ArgumentException("Plate cannot be null or empty");

        Placa = newPlate;
        Update();
    }

    public bool IsYear2024()
    {
        return Ano == 2024;
    }
}
