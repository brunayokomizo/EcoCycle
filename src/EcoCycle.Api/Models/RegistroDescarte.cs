namespace EcoCycle.Api.Models;

public sealed class RegistroDescarte
{
    public int Id { get; set; }
    public int PontoColetaId { get; set; }
    public int TipoResiduoId { get; set; }
    public required string Setor { get; set; }
    public decimal PesoKg { get; set; }
    public DateTime DataUtc { get; set; }
    public PontoColeta PontoColeta { get; set; } = null!;
    public TipoResiduo TipoResiduo { get; set; } = null!;
}
