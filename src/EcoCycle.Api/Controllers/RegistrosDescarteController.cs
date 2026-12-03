using System.ComponentModel.DataAnnotations;
using EcoCycle.Api.Services;
using EcoCycle.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoCycle.Api.Controllers;

[ApiController]
[Route("api/registros-descarte")]
[Authorize]
public sealed class RegistrosDescarteController(EcoCycleService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResponse<RegistroDescarteResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<RegistroDescarteResponse>>> Get(
        [FromQuery, Range(1, Pagination.MaximumPage)] int page = 1,
        [FromQuery, Range(1, Pagination.MaximumPageSize)] int pageSize = Pagination.DefaultPageSize,
        [FromQuery] int? pontoColetaId = null,
        [FromQuery] int? tipoResiduoId = null,
        CancellationToken cancellationToken = default) =>
        Ok(await service.ListRegistrosAsync(page, pageSize, pontoColetaId, tipoResiduoId, cancellationToken));

    [HttpPost]
    [Authorize(Roles = "Operador,Administrador")]
    [ProducesResponseType<RegistroDescarteResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegistroDescarteResponse>> Create(
        [FromBody] CriarRegistroDescarteRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateRegistroAsync(request, cancellationToken);
        if (result.Error == ServiceError.NotFound)
        {
            return NotFound(new ProblemDetails { Status = StatusCodes.Status404NotFound, Title = "Ponto ativo ou tipo de resíduo não encontrado." });
        }

        return CreatedAtAction(nameof(Get), new { page = 1, pageSize = Pagination.DefaultPageSize }, result.Value);
    }

    [HttpGet("~/api/auditoria/residuos-perigosos")]
    [Authorize(Roles = "Administrador,Logistica")]
    [ProducesResponseType<PagedResponse<AuditoriaDescarteResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<AuditoriaDescarteResponse>>> GetAuditoria(
        [FromQuery, Range(1, Pagination.MaximumPage)] int page = 1,
        [FromQuery, Range(1, Pagination.MaximumPageSize)] int pageSize = Pagination.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        Ok(await service.ListAuditoriaAsync(page, pageSize, cancellationToken));
}
