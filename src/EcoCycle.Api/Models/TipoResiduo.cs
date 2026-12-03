namespace EcoCycle.Api.Models;

public sealed class TipoResiduo
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public decimal FatorCarbonoEvitadoKg { get; set; }
    public ClassificacaoResiduo Classificacao { get; set; }
    public ICollection<RegistroDescarte> Registros { get; set; } = [];
}

public enum ClassificacaoResiduo
{
    Reciclavel,
    Perigoso
}
