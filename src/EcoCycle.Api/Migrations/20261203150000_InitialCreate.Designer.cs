using EcoCycle.Api.Data;
using EcoCycle.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoCycle.Api.Migrations;

public sealed partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.34")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);
        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity<PontoColeta>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Nome).IsUnique();
            entity.Property(x => x.Id).UseIdentityColumn();
            entity.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Localizacao).HasMaxLength(200).IsRequired();
            entity.Property(x => x.CapacidadeMaximaKg).HasPrecision(12, 2);
            entity.Property(x => x.VolumeAcumuladoKg).HasPrecision(12, 2).HasDefaultValue(0m);
            entity.Property(x => x.Ativo).IsRequired();
            entity.ToTable("PontoColeta", table =>
            {
                table.HasTrigger("TR_PontoColeta_GerarOrdem");
                table.HasCheckConstraint("CK_PontoColeta_Capacidade", "[CapacidadeMaximaKg] > 0");
                table.HasCheckConstraint("CK_PontoColeta_Volume", "[VolumeAcumuladoKg] >= 0");
            });
            entity.HasData(
                new PontoColeta { Id = 1, Nome = "Bloco A", Localizacao = "Campus - Bloco A", CapacidadeMaximaKg = 500m, VolumeAcumuladoKg = 0m, Ativo = true },
                new PontoColeta { Id = 2, Nome = "Fábrica 2", Localizacao = "Unidade industrial - Fábrica 2", CapacidadeMaximaKg = 1200m, VolumeAcumuladoKg = 0m, Ativo = true });
        });

        modelBuilder.Entity<TipoResiduo>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Nome).IsUnique();
            entity.Property(x => x.Id).UseIdentityColumn();
            entity.Property(x => x.Nome).HasMaxLength(80).IsRequired();
            entity.Property(x => x.FatorCarbonoEvitadoKg).HasPrecision(12, 4);
            entity.Property(x => x.Classificacao).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.ToTable("TipoResiduo", table =>
                table.HasCheckConstraint("CK_TipoResiduo_FatorCarbono", "[FatorCarbonoEvitadoKg] >= 0"));
            entity.HasData(
                new TipoResiduo { Id = 1, Nome = "Papel", FatorCarbonoEvitadoKg = 0.90m, Classificacao = ClassificacaoResiduo.Reciclavel },
                new TipoResiduo { Id = 2, Nome = "Plástico", FatorCarbonoEvitadoKg = 1.80m, Classificacao = ClassificacaoResiduo.Reciclavel },
                new TipoResiduo { Id = 3, Nome = "Metal", FatorCarbonoEvitadoKg = 2.50m, Classificacao = ClassificacaoResiduo.Reciclavel },
                new TipoResiduo { Id = 4, Nome = "E-waste", FatorCarbonoEvitadoKg = 0m, Classificacao = ClassificacaoResiduo.Perigoso });
        });

        modelBuilder.Entity<RegistroDescarte>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.DataUtc);
            entity.HasIndex(x => x.PontoColetaId);
            entity.HasIndex(x => x.TipoResiduoId);
            entity.Property(x => x.Id).UseIdentityColumn();
            entity.Property(x => x.PontoColetaId);
            entity.Property(x => x.TipoResiduoId);
            entity.Property(x => x.Setor).HasMaxLength(120).IsRequired();
            entity.Property(x => x.PesoKg).HasPrecision(12, 2);
            entity.Property(x => x.DataUtc).HasColumnType("datetime2");
            entity.ToTable("RegistroDescarte", table =>
            {
                table.HasTrigger("TR_RegistroDescarte_AtualizarVolume");
                table.HasTrigger("TR_RegistroDescarte_AuditoriaPerigoso");
                table.HasCheckConstraint("CK_RegistroDescarte_Peso", "[PesoKg] > 0");
            });
            entity.HasOne(x => x.PontoColeta).WithMany(x => x.Registros)
                .HasForeignKey(x => x.PontoColetaId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.TipoResiduo).WithMany(x => x.Registros)
                .HasForeignKey(x => x.TipoResiduoId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrdemColeta>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.PontoColetaId, x.Status });
            entity.Property(x => x.Id).UseIdentityColumn();
            entity.HasIndex(x => x.PontoColetaId)
                .IsUnique()
                .HasFilter("[Status] IN ('PENDENTE', 'EM_ANDAMENTO')");
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(x => x.DataSolicitacaoUtc).HasColumnType("datetime2");
            entity.ToTable("OrdemColeta", table => table.HasTrigger("TR_OrdemColeta_ResetarVolume"));
            entity.HasOne(x => x.PontoColeta).WithMany(x => x.Ordens)
                .HasForeignKey(x => x.PontoColetaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditoriaDescartePerigoso>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.RegistroDescarteId).IsUnique();
            entity.Property(x => x.Id).UseIdentityColumn();
            entity.Property(x => x.PontoColetaId);
            entity.Property(x => x.TipoResiduoId);
            entity.Property(x => x.Setor).HasMaxLength(120).IsRequired();
            entity.Property(x => x.PesoKg).HasPrecision(12, 2);
            entity.Property(x => x.DataDescarteUtc).HasColumnType("datetime2");
            entity.Property(x => x.DataAuditoriaUtc).HasColumnType("datetime2");
            entity.ToTable("AuditoriaDescartePerigoso");
            entity.HasOne(x => x.RegistroDescarte).WithOne()
                .HasForeignKey<AuditoriaDescartePerigoso>(x => x.RegistroDescarteId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
