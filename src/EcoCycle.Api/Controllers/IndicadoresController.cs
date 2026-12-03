using System.ComponentModel.DataAnnotations;
using EcoCycle.Api.Services;
using EcoCycle.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoCycle.Api.Controllers;

[ApiController]
[Route("api/indicadores")]
[Authorize]
public sealed class IndicadoresController(EcoCycleService service) : ControllerBase
{
    [HttpGet("sustentabilidade")]
    [ProducesResponseType<IndicadoresSustentabilidadeResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IndicadoresSustentabilidadeResponse>> GetSustentabilidade(
        [FromQuery] DateTimeOffset? inicioUtc = null,
        [FromQuery] DateTimeOffset? fimUtc = null,
        [FromQuery, Range(1, Pagination.MaximumPage)] int page = 1,
        [FromQuery, Range(1, Pagination.MaximumPageSize)] int pageSize = Pagination.DefaultPageSize,
        CancellationToken cancellationToken = default)
    {
        var result = await service.GetIndicadoresAsync(inicioUtc, fimUtc, page, pageSize, cancellationToken);
        if (result.Error == ServiceError.InvalidRange)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Intervalo de datas inválido.",
                Detail = "inicioUtc deve ser anterior ou igual a fimUtc."
            });
        }

        return Ok(result.Value);
    }
}
