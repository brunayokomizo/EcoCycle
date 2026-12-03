namespace EcoCycle.Api.Models;

public sealed class PontoColeta
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public required string Localizacao { get; set; }
    public decimal CapacidadeMaximaKg { get; set; }
    public decimal VolumeAcumuladoKg { get; set; }
    public bool Ativo { get; set; } = true;
    public ICollection<RegistroDescarte> Registros { get; set; } = [];
    public ICollection<OrdemColeta> Ordens { get; set; } = [];
}
