using System;
using EcoCycle.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace EcoCycle.Api.Migrations
{
    [DbContext(typeof(EcoCycleDbContext))]
    partial class EcoCycleDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.34")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("EcoCycle.Api.Models.AuditoriaDescartePerigoso", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime>("DataAuditoriaUtc")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("DataDescarteUtc")
                        .HasColumnType("datetime2");

                    b.Property<decimal>("PesoKg")
                        .HasPrecision(12, 2)
                        .HasColumnType("decimal(12,2)");

                    b.Property<int>("PontoColetaId")
                        .HasColumnType("int");

                    b.Property<int>("RegistroDescarteId")
                        .HasColumnType("int");

                    b.Property<string>("Setor")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("nvarchar(120)");

                    b.Property<int>("TipoResiduoId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("RegistroDescarteId")
                        .IsUnique();

                    b.ToTable("AuditoriaDescartePerigoso", (string)null);
                });

            modelBuilder.Entity("EcoCycle.Api.Models.OrdemColeta", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime>("DataSolicitacaoUtc")
                        .HasColumnType("datetime2");

                    b.Property<int>("PontoColetaId")
                        .HasColumnType("int");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.HasKey("Id");

                    b.HasIndex("PontoColetaId")
                        .IsUnique()
                        .HasFilter("[Status] IN ('PENDENTE', 'EM_ANDAMENTO')");

                    b.HasIndex("PontoColetaId", "Status");

                    b.ToTable("OrdemColeta", null, t => t.HasTrigger("TR_OrdemColeta_ResetarVolume"));
                });

            modelBuilder.Entity("EcoCycle.Api.Models.PontoColeta", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<bool>("Ativo")
                        .HasColumnType("bit");

                    b.Property<decimal>("CapacidadeMaximaKg")
                        .HasPrecision(12, 2)
                        .HasColumnType("decimal(12,2)");

                    b.Property<string>("Localizacao")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("nvarchar(120)");

                    b.Property<decimal>("VolumeAcumuladoKg")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(12, 2)
                        .HasColumnType("decimal(12,2)")
                        .HasDefaultValue(0m);

                    b.HasKey("Id");

                    b.HasIndex("Nome")
                        .IsUnique();

                    b.ToTable("PontoColeta", null, t =>
                        {
                            t.HasTrigger("TR_PontoColeta_GerarOrdem");

                            t.HasCheckConstraint("CK_PontoColeta_Capacidade", "[CapacidadeMaximaKg] > 0");

                            t.HasCheckConstraint("CK_PontoColeta_Volume", "[VolumeAcumuladoKg] >= 0");
                        });

                    b.HasData(
                        new
                        {
                            Id = 1,
                            Ativo = true,
                            CapacidadeMaximaKg = 500m,
                            Localizacao = "Campus - Bloco A",
                            Nome = "Bloco A",
                            VolumeAcumuladoKg = 0m
                        },
                        new
                        {
                            Id = 2,
                            Ativo = true,
                            CapacidadeMaximaKg = 1200m,
                            Localizacao = "Unidade industrial - Fábrica 2",
                            Nome = "Fábrica 2",
                            VolumeAcumuladoKg = 0m
                        });
                });

            modelBuilder.Entity("EcoCycle.Api.Models.RegistroDescarte", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime>("DataUtc")
                        .HasColumnType("datetime2");

                    b.Property<decimal>("PesoKg")
                        .HasPrecision(12, 2)
                        .HasColumnType("decimal(12,2)");

                    b.Property<int>("PontoColetaId")
                        .HasColumnType("int");

                    b.Property<string>("Setor")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("nvarchar(120)");

                    b.Property<int>("TipoResiduoId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("DataUtc");

                    b.HasIndex("PontoColetaId");

                    b.HasIndex("TipoResiduoId");

                    b.ToTable("RegistroDescarte", null, t =>
                        {
                            t.HasTrigger("TR_RegistroDescarte_AtualizarVolume");

                            t.HasTrigger("TR_RegistroDescarte_AuditoriaPerigoso");

                            t.HasCheckConstraint("CK_RegistroDescarte_Peso", "[PesoKg] > 0");
                        });
                });

            modelBuilder.Entity("EcoCycle.Api.Models.TipoResiduo", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<string>("Classificacao")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<decimal>("FatorCarbonoEvitadoKg")
                        .HasPrecision(12, 4)
                        .HasColumnType("decimal(12,4)");

                    b.Property<string>("Nome")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("nvarchar(80)");

                    b.HasKey("Id");

                    b.HasIndex("Nome")
                        .IsUnique();

                    b.ToTable("TipoResiduo", null, t =>
                        {
                            t.HasCheckConstraint("CK_TipoResiduo_FatorCarbono", "[FatorCarbonoEvitadoKg] >= 0");
                        });

                    b.HasData(
                        new
                        {
                            Id = 1,
                            Classificacao = "Reciclavel",
                            FatorCarbonoEvitadoKg = 0.90m,
                            Nome = "Papel"
                        },
                        new
                        {
                            Id = 2,
                            Classificacao = "Reciclavel",
                            FatorCarbonoEvitadoKg = 1.80m,
                            Nome = "Plástico"
                        },
                        new
                        {
                            Id = 3,
                            Classificacao = "Reciclavel",
                            FatorCarbonoEvitadoKg = 2.50m,
                            Nome = "Metal"
                        },
                        new
                        {
                            Id = 4,
                            Classificacao = "Perigoso",
                            FatorCarbonoEvitadoKg = 0m,
                            Nome = "E-waste"
                        });
                });

            modelBuilder.Entity("EcoCycle.Api.Models.AuditoriaDescartePerigoso", b =>
                {
                    b.HasOne("EcoCycle.Api.Models.RegistroDescarte", "RegistroDescarte")
                        .WithOne()
                        .HasForeignKey("EcoCycle.Api.Models.AuditoriaDescartePerigoso", "RegistroDescarteId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("RegistroDescarte");
                });

            modelBuilder.Entity("EcoCycle.Api.Models.OrdemColeta", b =>
                {
                    b.HasOne("EcoCycle.Api.Models.PontoColeta", "PontoColeta")
                        .WithMany("Ordens")
                        .HasForeignKey("PontoColetaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("PontoColeta");
                });

            modelBuilder.Entity("EcoCycle.Api.Models.RegistroDescarte", b =>
                {
                    b.HasOne("EcoCycle.Api.Models.PontoColeta", "PontoColeta")
                        .WithMany("Registros")
                        .HasForeignKey("PontoColetaId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("EcoCycle.Api.Models.TipoResiduo", "TipoResiduo")
                        .WithMany("Registros")
                        .HasForeignKey("TipoResiduoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("PontoColeta");

                    b.Navigation("TipoResiduo");
                });

            modelBuilder.Entity("EcoCycle.Api.Models.PontoColeta", b =>
                {
                    b.Navigation("Ordens");

                    b.Navigation("Registros");
                });

            modelBuilder.Entity("EcoCycle.Api.Models.TipoResiduo", b =>
                {
                    b.Navigation("Registros");
                });
#pragma warning restore 612, 618
        }
    }
}
