using System.ComponentModel.DataAnnotations;
using EcoCycle.Api.Services;
using EcoCycle.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoCycle.Api.Controllers;

[ApiController]
[Route("api/tipos-residuo")]
[Authorize]
public sealed class TiposResiduoController(EcoCycleService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResponse<TipoResiduoResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<TipoResiduoResponse>>> Get(
        [FromQuery, Range(1, Pagination.MaximumPage)] int page = 1,
        [FromQuery, Range(1, Pagination.MaximumPageSize)] int pageSize = Pagination.DefaultPageSize,
        CancellationToken cancellationToken = default) =>
        Ok(await service.ListTiposAsync(page, pageSize, cancellationToken));

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType<TipoResiduoResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<TipoResiduoResponse>> Create(
        [FromBody] CriarTipoResiduoRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateTipoAsync(request, cancellationToken);
        if (result.Error is not null)
        {
            return Conflict(new ProblemDetails { Status = StatusCodes.Status409Conflict, Title = "Já existe um tipo de resíduo com esse nome." });
        }

        return CreatedAtAction(nameof(Get), new { page = 1, pageSize = Pagination.DefaultPageSize }, result.Value);
    }
}
