using EcoCycle.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoCycle.Api.Data;

public sealed class EcoCycleDbContext(DbContextOptions<EcoCycleDbContext> options) : DbContext(options)
{
    public DbSet<PontoColeta> PontosColeta => Set<PontoColeta>();
    public DbSet<TipoResiduo> TiposResiduo => Set<TipoResiduo>();
    public DbSet<RegistroDescarte> RegistrosDescarte => Set<RegistroDescarte>();
    public DbSet<OrdemColeta> OrdensColeta => Set<OrdemColeta>();
    public DbSet<AuditoriaDescartePerigoso> AuditoriaDescartePerigoso => Set<AuditoriaDescartePerigoso>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PontoColeta>(entity =>
        {
            entity.ToTable("PontoColeta", table =>
            {
                table.HasTrigger("TR_PontoColeta_GerarOrdem");
                table.HasCheckConstraint("CK_PontoColeta_Capacidade", "[CapacidadeMaximaKg] > 0");
                table.HasCheckConstraint("CK_PontoColeta_Volume", "[VolumeAcumuladoKg] >= 0");
            });
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Localizacao).HasMaxLength(200).IsRequired();
            entity.Property(x => x.CapacidadeMaximaKg).HasPrecision(12, 2);
            entity.Property(x => x.VolumeAcumuladoKg).HasPrecision(12, 2).HasDefaultValue(0);
            entity.HasIndex(x => x.Nome).IsUnique();
            entity.HasData(
                new PontoColeta { Id = 1, Nome = "Bloco A", Localizacao = "Campus - Bloco A", CapacidadeMaximaKg = 500, VolumeAcumuladoKg = 0, Ativo = true },
                new PontoColeta { Id = 2, Nome = "Fábrica 2", Localizacao = "Unidade industrial - Fábrica 2", CapacidadeMaximaKg = 1200, VolumeAcumuladoKg = 0, Ativo = true });
        });

        modelBuilder.Entity<TipoResiduo>(entity =>
        {
            entity.ToTable("TipoResiduo", table =>
                table.HasCheckConstraint("CK_TipoResiduo_FatorCarbono", "[FatorCarbonoEvitadoKg] >= 0"));
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nome).HasMaxLength(80).IsRequired();
            entity.Property(x => x.FatorCarbonoEvitadoKg).HasPrecision(12, 4);
            entity.Property(x => x.Classificacao).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.HasIndex(x => x.Nome).IsUnique();
            entity.HasData(
                new TipoResiduo { Id = 1, Nome = "Papel", FatorCarbonoEvitadoKg = 0.90m, Classificacao = ClassificacaoResiduo.Reciclavel },
                new TipoResiduo { Id = 2, Nome = "Plástico", FatorCarbonoEvitadoKg = 1.80m, Classificacao = ClassificacaoResiduo.Reciclavel },
                new TipoResiduo { Id = 3, Nome = "Metal", FatorCarbonoEvitadoKg = 2.50m, Classificacao = ClassificacaoResiduo.Reciclavel },
                new TipoResiduo { Id = 4, Nome = "E-waste", FatorCarbonoEvitadoKg = 0m, Classificacao = ClassificacaoResiduo.Perigoso });
        });

        modelBuilder.Entity<RegistroDescarte>(entity =>
        {
            entity.ToTable("RegistroDescarte", table =>
            {
                table.HasTrigger("TR_RegistroDescarte_AtualizarVolume");
                table.HasTrigger("TR_RegistroDescarte_AuditoriaPerigoso");
                table.HasCheckConstraint("CK_RegistroDescarte_Peso", "[PesoKg] > 0");
            });
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Setor).HasMaxLength(120).IsRequired();
            entity.Property(x => x.PesoKg).HasPrecision(12, 2);
            entity.Property(x => x.DataUtc).HasColumnType("datetime2");
            entity.HasIndex(x => x.DataUtc);
            entity.HasOne(x => x.PontoColeta).WithMany(x => x.Registros)
                .HasForeignKey(x => x.PontoColetaId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.TipoResiduo).WithMany(x => x.Registros)
                .HasForeignKey(x => x.TipoResiduoId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrdemColeta>(entity =>
        {
            entity.ToTable("OrdemColeta", table => table.HasTrigger("TR_OrdemColeta_ResetarVolume"));
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(x => x.DataSolicitacaoUtc).HasColumnType("datetime2");
            entity.HasIndex(x => new { x.PontoColetaId, x.Status });
            entity.HasIndex(x => x.PontoColetaId)
                .IsUnique()
                .HasFilter("[Status] IN ('PENDENTE', 'EM_ANDAMENTO')");
            entity.HasOne(x => x.PontoColeta).WithMany(x => x.Ordens)
                .HasForeignKey(x => x.PontoColetaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditoriaDescartePerigoso>(entity =>
        {
            entity.ToTable("AuditoriaDescartePerigoso");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Setor).HasMaxLength(120).IsRequired();
            entity.Property(x => x.PesoKg).HasPrecision(12, 2);
            entity.Property(x => x.DataDescarteUtc).HasColumnType("datetime2");
            entity.Property(x => x.DataAuditoriaUtc).HasColumnType("datetime2");
            entity.HasIndex(x => x.RegistroDescarteId).IsUnique();
            entity.HasOne(x => x.RegistroDescarte).WithOne()
                .HasForeignKey<AuditoriaDescartePerigoso>(x => x.RegistroDescarteId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
