namespace EcoCycle.Api.Models;

public sealed class OrdemColeta
{
    public int Id { get; set; }
    public int PontoColetaId { get; set; }
    public DateTime DataSolicitacaoUtc { get; set; }
    public StatusOrdemColeta Status { get; set; }
    public PontoColeta PontoColeta { get; set; } = null!;
}

public enum StatusOrdemColeta
{
    PENDENTE,
    EM_ANDAMENTO,
    CONCLUIDO
}
