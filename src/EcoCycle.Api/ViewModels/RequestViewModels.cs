using System.ComponentModel.DataAnnotations;
using EcoCycle.Api.Models;

namespace EcoCycle.Api.ViewModels;

public sealed class LoginRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public required string Username { get; init; }

    [Required, StringLength(200, MinimumLength = 1)]
    public required string Password { get; init; }
}

public sealed record TokenResponse(string AccessToken, string TokenType, DateTime ExpiresAtUtc, string Role);

public sealed class CriarPontoColetaRequest
{
    [Required, StringLength(120, MinimumLength = 2)]
    public required string Nome { get; init; }

    [Required, StringLength(200, MinimumLength = 2)]
    public required string Localizacao { get; init; }

    [Range(typeof(decimal), "0.01", "9999999999")]
    [DecimalScale(2)]
    public decimal CapacidadeMaximaKg { get; init; }
}

public sealed class CriarTipoResiduoRequest
{
    [Required, StringLength(80, MinimumLength = 2)]
    public required string Nome { get; init; }

    [Range(typeof(decimal), "0", "99999999")]
    [DecimalScale(4)]
    public decimal FatorCarbonoEvitadoKg { get; init; }

    [EnumDataType(typeof(ClassificacaoResiduo))]
    public ClassificacaoResiduo Classificacao { get; init; }
}

public sealed class CriarRegistroDescarteRequest
{
    [Range(1, int.MaxValue)]
    public int PontoColetaId { get; init; }

    [Range(1, int.MaxValue)]
    public int TipoResiduoId { get; init; }

    [Required, StringLength(120, MinimumLength = 2)]
    public required string Setor { get; init; }

    [Range(typeof(decimal), "0.01", "9999999999")]
    [DecimalScale(2)]
    public decimal PesoKg { get; init; }
}

public sealed class AtualizarStatusOrdemRequest
{
    [EnumDataType(typeof(StatusOrdemColeta))]
    public StatusOrdemColeta Status { get; init; }
}
