using MotoRental.Domain.Enums;

namespace MotoRental.Domain.Entities;

public class Locacao : Entity
{
    public string Identificador { get; private set; } = string.Empty;
    public decimal ValorDiaria { get; private set; }
    public string EntregadorId { get; private set; } = string.Empty;
    public string MotoId { get; private set; } = string.Empty;
    public DateTime DataInicio { get; private set; }
    public DateTime DataTermino { get; private set; }
    public DateTime DataPrevisaoTermino { get; private set; }
    public DateTime? DataDevolucao { get; private set; }
    public PlanoLocacao Plano { get; private set; }
    public decimal? ValorTotal { get; private set; }
    public decimal? ValorMulta { get; private set; }
    public decimal? ValorAdicional { get; private set; }

    private Locacao() { }

    public Locacao(string identificador, string entregadorId, string motoId, 
                   DateTime dataInicio, DateTime dataTermino, DateTime dataPrevisaoTermino, 
                   PlanoLocacao plano)
    {
        Identificador = identificador;
        EntregadorId = entregadorId;
        MotoId = motoId;
        DataInicio = dataInicio;
        DataTermino = dataTermino;
        DataPrevisaoTermino = dataPrevisaoTermino;
        Plano = plano;
        ValorDiaria = GetDailyRate(plano);
    }

    public void SetReturnDate(DateTime dataDevolucao)
    {
        DataDevolucao = dataDevolucao;
        CalculateTotalValue();
        Update();
    }

    private void CalculateTotalValue()
    {
        if (DataDevolucao == null) return;

        var actualDays = (DataDevolucao.Value - DataInicio).Days + 1;
        var plannedDays = (DataPrevisaoTermino - DataInicio).Days + 1;

        ValorTotal = actualDays * ValorDiaria;

        if (DataDevolucao < DataPrevisaoTermino)
        {
            // Early return - penalty
            var unusedDays = plannedDays - actualDays;
            var penaltyRate = GetPenaltyRate(Plano);
            ValorMulta = unusedDays * ValorDiaria * penaltyRate;
            ValorTotal += ValorMulta;
        }
        else if (DataDevolucao > DataPrevisaoTermino)
        {
            // Late return - additional fee
            var extraDays = (DataDevolucao.Value - DataPrevisaoTermino).Days;
            ValorAdicional = extraDays * 50m; // R$50 per extra day
            ValorTotal += ValorAdicional;
        }
    }

    private static decimal GetDailyRate(PlanoLocacao plano)
    {
        return plano switch
        {
            PlanoLocacao.SeteDias => 30m,
            PlanoLocacao.QuinzeDias => 28m,
            PlanoLocacao.TrintaDias => 22m,
            PlanoLocacao.QuarentaCincoDias => 20m,
            PlanoLocacao.CinquentaDias => 18m,
            _ => throw new ArgumentException("Invalid plan")
        };
    }

    private static decimal GetPenaltyRate(PlanoLocacao plano)
    {
        return plano switch
        {
            PlanoLocacao.SeteDias => 0.20m, // 20%
            PlanoLocacao.QuinzeDias => 0.40m, // 40%
            _ => 0m // Other plans don't have penalty
        };
    }
}
