using System.ComponentModel.DataAnnotations;
using EcoCycle.Api.Models;
using EcoCycle.Api.Services;
using EcoCycle.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoCycle.Api.Controllers;

[ApiController]
[Route("api/ordens-coleta")]
[Authorize(Roles = "Logistica,Administrador")]
public sealed class OrdensColetaController(EcoCycleService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResponse<OrdemColetaResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<OrdemColetaResponse>>> Get(
        [FromQuery, Range(1, Pagination.MaximumPage)] int page = 1,
        [FromQuery, Range(1, Pagination.MaximumPageSize)] int pageSize = Pagination.DefaultPageSize,
        [FromQuery] StatusOrdemColeta? status = null,
        CancellationToken cancellationToken = default) =>
        Ok(await service.ListOrdensAsync(page, pageSize, status, cancellationToken));

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<OrdemColetaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrdemColetaResponse>> UpdateStatus(
        int id,
        [FromBody] AtualizarStatusOrdemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateOrderStatusAsync(id, request.Status, cancellationToken);
        if (result.Error == ServiceError.NotFound)
        {
            return NotFound(new ProblemDetails { Status = StatusCodes.Status404NotFound, Title = "Ordem de coleta não encontrada." });
        }
        if (result.Error == ServiceError.Conflict)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Transição de status inválida.",
                Detail = "Uma ordem pode avançar de PENDENTE para EM_ANDAMENTO ou CONCLUIDO, e de EM_ANDAMENTO para CONCLUIDO."
            });
        }

        return Ok(result.Value);
    }
}
