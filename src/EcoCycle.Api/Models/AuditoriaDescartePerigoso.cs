namespace EcoCycle.Api.Models;

public sealed class AuditoriaDescartePerigoso
{
    public int Id { get; set; }
    public int RegistroDescarteId { get; set; }
    public int PontoColetaId { get; set; }
    public int TipoResiduoId { get; set; }
    public required string Setor { get; set; }
    public decimal PesoKg { get; set; }
    public DateTime DataDescarteUtc { get; set; }
    public DateTime DataAuditoriaUtc { get; set; }
    public RegistroDescarte RegistroDescarte { get; set; } = null!;
}
