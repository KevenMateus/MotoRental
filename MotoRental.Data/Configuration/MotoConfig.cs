using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MotoRental.Domain.Entities;

namespace MotoRental.Data.Configuration;

public class MotoConfig : IEntityTypeConfiguration<Moto>
{
    public void Configure(EntityTypeBuilder<Moto> builder)
    {
        builder.HasKey(e => e.Id);
        
        builder.HasIndex(e => e.Placa).IsUnique();
        
        builder.Property(e => e.Identificador)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.Modelo)
            .IsRequired()
            .HasMaxLength(100);
            
        builder.Property(e => e.Placa)
            .IsRequired()
            .HasMaxLength(10);
            
        builder.Property(e => e.Ano)
            .IsRequired();
    }
}
