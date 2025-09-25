using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotoRental.Domain.Entities;

namespace MotoRental.Data.Configuration;

public class LocacaoConfig : IEntityTypeConfiguration<Locacao>
{
    public void Configure(EntityTypeBuilder<Locacao> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.Property(e => e.Identificador)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.EntregadorId)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.MotoId)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.ValorDiaria)
            .HasPrecision(18, 2);
            
        builder.Property(e => e.ValorTotal)
            .HasPrecision(18, 2);
            
        builder.Property(e => e.ValorMulta)
            .HasPrecision(18, 2);
            
        builder.Property(e => e.ValorAdicional)
            .HasPrecision(18, 2);
            
        builder.Property(e => e.DataInicio)
            .IsRequired();
            
        builder.Property(e => e.DataTermino)
            .IsRequired();
            
        builder.Property(e => e.DataPrevisaoTermino)
            .IsRequired();
    }
}
