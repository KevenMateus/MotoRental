using MotoRental.Domain.Enums;

namespace MotoRental.Domain.Entities;

public class Entregador : Entity
{
    public string Identificador { get; private set; } = string.Empty;
    public string Nome { get; private set; } = string.Empty;
    public string Cnpj { get; private set; } = string.Empty;
    public DateTime DataNascimento { get; private set; }
    public string NumeroCnh { get; private set; } = string.Empty;
    public TipoCnh TipoCnh { get; private set; }
    public string? ImagemCnhPath { get; private set; }

    private Entregador() { }

    public Entregador(string identificador, string nome, string cnpj, DateTime dataNascimento, 
                     string numeroCnh, TipoCnh tipoCnh)
    {
        Identificador = identificador;
        Nome = nome;
        Cnpj = cnpj;
        DataNascimento = dataNascimento;
        NumeroCnh = numeroCnh;
        TipoCnh = tipoCnh;
    }

    public void UpdateCnhImage(string imagePath)
    {
        ImagemCnhPath = imagePath;
        Update();
    }

    public bool CanRentMoto()
    {
        return TipoCnh == TipoCnh.A || TipoCnh == TipoCnh.AB;
    }
}
