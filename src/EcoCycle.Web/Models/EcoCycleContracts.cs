namespace EcoCycle.Web.Models;

public sealed record TokenResponse(string AccessToken, string TokenType, DateTime ExpiresAtUtc, string Role);

public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public sealed record CollectionPoint(
    int Id,
    string Nome,
    string Localizacao,
    decimal CapacidadeMaximaKg,
    decimal VolumeAcumuladoKg,
    decimal PercentualOcupado,
    bool Ativo);

public sealed record WasteType(
    int Id,
    string Nome,
    decimal FatorCarbonoEvitadoKg,
    string Classificacao);

public sealed record DisposalRecord(
    int Id,
    int PontoColetaId,
    string PontoColeta,
    int TipoResiduoId,
    string TipoResiduo,
    string Setor,
    decimal PesoKg,
    DateTime DataUtc,
    decimal CarbonoEvitadoKg);

public sealed record CollectionOrder(
    int Id,
    int PontoColetaId,
    string PontoColeta,
    DateTime DataSolicitacaoUtc,
    string Status);

public sealed record HazardousWasteAudit(
    int Id,
    int RegistroDescarteId,
    int PontoColetaId,
    int TipoResiduoId,
    string Setor,
    decimal PesoKg,
    DateTime DataDescarteUtc,
    DateTime DataAuditoriaUtc);

public sealed record WasteImpact(string TipoResiduo, decimal PesoTotalKg, decimal CarbonoEvitadoKg);

public sealed record SustainabilitySummary(
    decimal PesoTotalDesviadoAterroKg,
    decimal CarbonoEvitadoKg,
    int TotalDescartes,
    PagedResponse<WasteImpact> PorTipo);

public sealed record CreateDisposalRequest(int PontoColetaId, int TipoResiduoId, string Setor, decimal PesoKg);

public sealed record CreatePointRequest(string Nome, string Localizacao, decimal CapacidadeMaximaKg);

public sealed record CreateWasteTypeRequest(
    string Nome,
    decimal FatorCarbonoEvitadoKg,
    string Classificacao);

public sealed record UpdateOrderStatusRequest(string Status);
