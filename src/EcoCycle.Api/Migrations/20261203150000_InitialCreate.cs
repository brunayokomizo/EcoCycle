using EcoCycle.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoCycle.Api.Migrations;

[DbContext(typeof(EcoCycleDbContext))]
[Migration("20261203150000_InitialCreate")]
public sealed partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PontoColeta",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Localizacao = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                CapacidadeMaximaKg = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                VolumeAcumuladoKg = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0m),
                Ativo = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PontoColeta", x => x.Id);
                table.CheckConstraint("CK_PontoColeta_Capacidade", "[CapacidadeMaximaKg] > 0");
                table.CheckConstraint("CK_PontoColeta_Volume", "[VolumeAcumuladoKg] >= 0");
            });

        migrationBuilder.CreateTable(
            name: "TipoResiduo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Nome = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                FatorCarbonoEvitadoKg = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: false),
                Classificacao = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TipoResiduo", x => x.Id);
                table.CheckConstraint("CK_TipoResiduo_FatorCarbono", "[FatorCarbonoEvitadoKg] >= 0");
            });

        migrationBuilder.CreateTable(
            name: "OrdemColeta",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                PontoColetaId = table.Column<int>(type: "int", nullable: false),
                DataSolicitacaoUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrdemColeta", x => x.Id);
                table.ForeignKey("FK_OrdemColeta_PontoColeta_PontoColetaId", x => x.PontoColetaId, "PontoColeta", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "RegistroDescarte",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                PontoColetaId = table.Column<int>(type: "int", nullable: false),
                TipoResiduoId = table.Column<int>(type: "int", nullable: false),
                Setor = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                PesoKg = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                DataUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RegistroDescarte", x => x.Id);
                table.CheckConstraint("CK_RegistroDescarte_Peso", "[PesoKg] > 0");
                table.ForeignKey("FK_RegistroDescarte_PontoColeta_PontoColetaId", x => x.PontoColetaId, "PontoColeta", "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_RegistroDescarte_TipoResiduo_TipoResiduoId", x => x.TipoResiduoId, "TipoResiduo", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AuditoriaDescartePerigoso",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                RegistroDescarteId = table.Column<int>(type: "int", nullable: false),
                PontoColetaId = table.Column<int>(type: "int", nullable: false),
                TipoResiduoId = table.Column<int>(type: "int", nullable: false),
                Setor = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                PesoKg = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                DataDescarteUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                DataAuditoriaUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditoriaDescartePerigoso", x => x.Id);
                table.ForeignKey("FK_AuditoriaDescartePerigoso_RegistroDescarte_RegistroDescarteId", x => x.RegistroDescarteId, "RegistroDescarte", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex("IX_PontoColeta_Nome", "PontoColeta", "Nome", unique: true);
        migrationBuilder.CreateIndex("IX_TipoResiduo_Nome", "TipoResiduo", "Nome", unique: true);
        migrationBuilder.CreateIndex("IX_OrdemColeta_PontoColetaId_Status", "OrdemColeta", new[] { "PontoColetaId", "Status" });
        migrationBuilder.CreateIndex(
            name: "IX_OrdemColeta_PontoColetaId_Ativa",
            table: "OrdemColeta",
            column: "PontoColetaId",
            unique: true,
            filter: "[Status] IN ('PENDENTE', 'EM_ANDAMENTO')");
        migrationBuilder.CreateIndex("IX_RegistroDescarte_DataUtc", "RegistroDescarte", "DataUtc");
        migrationBuilder.CreateIndex("IX_RegistroDescarte_PontoColetaId", "RegistroDescarte", "PontoColetaId");
        migrationBuilder.CreateIndex("IX_RegistroDescarte_TipoResiduoId", "RegistroDescarte", "TipoResiduoId");
        migrationBuilder.CreateIndex("IX_AuditoriaDescartePerigoso_RegistroDescarteId", "AuditoriaDescartePerigoso", "RegistroDescarteId", unique: true);

        migrationBuilder.InsertData(
            "PontoColeta",
            new[] { "Id", "Ativo", "CapacidadeMaximaKg", "Localizacao", "Nome", "VolumeAcumuladoKg" },
            new object[,]
            {
                { 1, true, 500m, "Campus - Bloco A", "Bloco A", 0m },
                { 2, true, 1200m, "Unidade industrial - Fábrica 2", "Fábrica 2", 0m }
            });
        migrationBuilder.InsertData(
            "TipoResiduo",
            new[] { "Id", "Classificacao", "FatorCarbonoEvitadoKg", "Nome" },
            new object[,]
            {
                { 1, "Reciclavel", 0.90m, "Papel" },
                { 2, "Reciclavel", 1.80m, "Plástico" },
                { 3, "Reciclavel", 2.50m, "Metal" },
                { 4, "Perigoso", 0m, "E-waste" }
            });

        migrationBuilder.Sql("""
            CREATE OR ALTER TRIGGER dbo.TR_RegistroDescarte_AtualizarVolume
            ON dbo.RegistroDescarte
            AFTER INSERT
            AS
            BEGIN
                SET NOCOUNT ON;
                DECLARE @Novos TABLE (PontoColetaId int PRIMARY KEY, PesoTotal decimal(12,2));
                INSERT INTO @Novos (PontoColetaId, PesoTotal)
                    SELECT PontoColetaId, SUM(PesoKg) FROM inserted GROUP BY PontoColetaId;

                UPDATE p
                    SET VolumeAcumuladoKg = p.VolumeAcumuladoKg + n.PesoTotal
                FROM dbo.PontoColeta AS p
                INNER JOIN @Novos AS n ON n.PontoColetaId = p.Id
                WHERE p.VolumeAcumuladoKg + n.PesoTotal <= p.CapacidadeMaximaKg;

                DECLARE @Atualizados int = @@ROWCOUNT;
                IF @Atualizados <> (SELECT COUNT(*) FROM @Novos)
                    THROW 51001, 'Capacidade do ponto de coleta excedida.', 1;
            END;
            """);

        migrationBuilder.Sql("""
            CREATE OR ALTER TRIGGER dbo.TR_PontoColeta_GerarOrdem
            ON dbo.PontoColeta
            AFTER UPDATE
            AS
            BEGIN
                SET NOCOUNT ON;
                INSERT INTO dbo.OrdemColeta (PontoColetaId, DataSolicitacaoUtc, Status)
                    SELECT i.Id, SYSUTCDATETIME(), 'PENDENTE'
                    FROM inserted AS i
                    WHERE i.VolumeAcumuladoKg >= i.CapacidadeMaximaKg * 0.80
                      AND NOT EXISTS (
                          SELECT 1 FROM dbo.OrdemColeta AS o WITH (UPDLOCK, HOLDLOCK, INDEX(IX_OrdemColeta_PontoColetaId_Ativa))
                          WHERE o.PontoColetaId = i.Id AND o.Status IN ('PENDENTE', 'EM_ANDAMENTO')
                      );
            END;
            """);

        migrationBuilder.Sql("""
            CREATE OR ALTER TRIGGER dbo.TR_RegistroDescarte_AuditoriaPerigoso
            ON dbo.RegistroDescarte
            AFTER INSERT
            AS
            BEGIN
                SET NOCOUNT ON;
                INSERT INTO dbo.AuditoriaDescartePerigoso
                    (RegistroDescarteId, PontoColetaId, TipoResiduoId, Setor, PesoKg, DataDescarteUtc, DataAuditoriaUtc)
                    SELECT i.Id, i.PontoColetaId, i.TipoResiduoId, i.Setor, i.PesoKg, i.DataUtc, SYSUTCDATETIME()
                    FROM inserted AS i
                    INNER JOIN dbo.TipoResiduo AS t ON t.Id = i.TipoResiduoId
                    WHERE t.Classificacao = 'Perigoso';
            END;
            """);

        migrationBuilder.Sql("""
            CREATE OR ALTER TRIGGER dbo.TR_OrdemColeta_ResetarVolume
            ON dbo.OrdemColeta
            AFTER UPDATE
            AS
            BEGIN
                SET NOCOUNT ON;
                UPDATE p SET VolumeAcumuladoKg = 0
                FROM dbo.PontoColeta AS p
                INNER JOIN inserted AS i ON i.PontoColetaId = p.Id
                INNER JOIN deleted AS d ON d.Id = i.Id
                WHERE i.Status = 'CONCLUIDO' AND d.Status <> 'CONCLUIDO';
            END;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.TR_OrdemColeta_ResetarVolume;");
        migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.TR_RegistroDescarte_AuditoriaPerigoso;");
        migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.TR_PontoColeta_GerarOrdem;");
        migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.TR_RegistroDescarte_AtualizarVolume;");
        migrationBuilder.DropTable(name: "AuditoriaDescartePerigoso");
        migrationBuilder.DropTable(name: "OrdemColeta");
        migrationBuilder.DropTable(name: "RegistroDescarte");
        migrationBuilder.DropTable(name: "TipoResiduo");
        migrationBuilder.DropTable(name: "PontoColeta");
    }
}
