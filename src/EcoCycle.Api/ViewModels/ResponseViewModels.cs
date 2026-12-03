using EcoCycle.Api.Models;

namespace EcoCycle.Api.ViewModels;

public sealed record PontoColetaResponse(
    int Id,
    string Nome,
    string Localizacao,
    decimal CapacidadeMaximaKg,
    decimal VolumeAcumuladoKg,
    decimal PercentualOcupado,
    bool Ativo);

public sealed record TipoResiduoResponse(
    int Id,
    string Nome,
    decimal FatorCarbonoEvitadoKg,
    ClassificacaoResiduo Classificacao);

public sealed record RegistroDescarteResponse(
    int Id,
    int PontoColetaId,
    string PontoColeta,
    int TipoResiduoId,
    string TipoResiduo,
    string Setor,
    decimal PesoKg,
    DateTime DataUtc,
    decimal CarbonoEvitadoKg);

public sealed record OrdemColetaResponse(
    int Id,
    int PontoColetaId,
    string PontoColeta,
    DateTime DataSolicitacaoUtc,
    StatusOrdemColeta Status);

public sealed record AuditoriaDescarteResponse(
    int Id,
    int RegistroDescarteId,
    int PontoColetaId,
    int TipoResiduoId,
    string Setor,
    decimal PesoKg,
    DateTime DataDescarteUtc,
    DateTime DataAuditoriaUtc);

public sealed record IndicadorResiduoResponse(
    string TipoResiduo,
    decimal PesoTotalKg,
    decimal CarbonoEvitadoKg);

public sealed record IndicadoresSustentabilidadeResponse(
    decimal PesoTotalDesviadoAterroKg,
    decimal CarbonoEvitadoKg,
    int TotalDescartes,
    PagedResponse<IndicadorResiduoResponse> PorTipo);
