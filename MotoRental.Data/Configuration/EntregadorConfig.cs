using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotoRental.Domain.Entities;

namespace MotoRental.Data.Configuration;

public class EntregadorConfig : IEntityTypeConfiguration<Entregador>
{
    public void Configure(EntityTypeBuilder<Entregador> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.HasIndex(e => e.Cnpj).IsUnique();
        builder.HasIndex(e => e.NumeroCnh).IsUnique();
        
        builder.Property(e => e.Identificador)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.Nome)
            .IsRequired()
            .HasMaxLength(200);
            
        builder.Property(e => e.Cnpj)
            .IsRequired()
            .HasMaxLength(14);
            
        builder.Property(e => e.NumeroCnh)
            .IsRequired()
            .HasMaxLength(20);
            
        builder.Property(e => e.ImagemCnhPath)
            .HasMaxLength(500);
            
        builder.Property(e => e.DataNascimento)
            .IsRequired();
    }
}
