using System.ComponentModel.DataAnnotations;
using EcoCycle.Api.Services;
using EcoCycle.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoCycle.Api.Controllers;

[ApiController]
[Route("api/pontos-coleta")]
[Authorize]
public sealed class PontosColetaController(EcoCycleService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResponse<PontoColetaResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<PontoColetaResponse>>> Get(
        [FromQuery, Range(1, Pagination.MaximumPage)] int page = 1,
        [FromQuery, Range(1, Pagination.MaximumPageSize)] int pageSize = Pagination.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        Ok(await service.ListPontosAsync(page, pageSize, cancellationToken));

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<PontoColetaResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<PontoColetaResponse>> Create(
        [FromBody] CriarPontoColetaRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreatePontoAsync(request, cancellationToken);
        if (result.Error is not null)
        {
            return Conflict(new ProblemDetails { Status = StatusCodes.Status409Conflict, Title = "Já existe um ponto com esse nome." });
        }

        return CreatedAtAction(nameof(Get), new { page = 1, pageSize = Pagination.DefaultPageSize }, result.Value);
    }
}
