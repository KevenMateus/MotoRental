using Microsoft.EntityFrameworkCore;
using MotoRental.Domain.Entities;

namespace MotoRental.Data.Context;

public class MotoRentalContext : DbContext
{
    public MotoRentalContext(DbContextOptions<MotoRentalContext> options) : base(options)
    {
    }

    public DbSet<Moto> Motos { get; set; }
    public DbSet<Entregador> Entregadores { get; set; }
    public DbSet<Locacao> Locacoes { get; set; }
    public DbSet<MotoNotification> MotoNotifications { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Moto configuration
        modelBuilder.Entity<Moto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Placa).IsUnique();
            entity.Property(e => e.Identificador).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Modelo).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Placa).IsRequired().HasMaxLength(10);
        });

        // Entregador configuration
        modelBuilder.Entity<Entregador>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Cnpj).IsUnique();
            entity.HasIndex(e => e.NumeroCnh).IsUnique();
            entity.Property(e => e.Identificador).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Cnpj).IsRequired().HasMaxLength(14);
            entity.Property(e => e.NumeroCnh).IsRequired().HasMaxLength(20);
            entity.Property(e => e.ImagemCnhPath).HasMaxLength(500);
        });

        // Locacao configuration
        modelBuilder.Entity<Locacao>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Identificador).IsRequired().HasMaxLength(100);
            entity.Property(e => e.EntregadorId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.MotoId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.ValorDiaria).HasPrecision(18, 2);
            entity.Property(e => e.ValorTotal).HasPrecision(18, 2);
            entity.Property(e => e.ValorMulta).HasPrecision(18, 2);
            entity.Property(e => e.ValorAdicional).HasPrecision(18, 2);
        });

        // MotoNotification configuration
        modelBuilder.Entity<MotoNotification>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MotoId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Message).IsRequired().HasMaxLength(500);
        });

        // Usuario configuration
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Tipo).IsRequired().HasConversion<int>();
            entity.Property(e => e.Ativo).IsRequired().HasDefaultValue(true);
        });
    }
}
