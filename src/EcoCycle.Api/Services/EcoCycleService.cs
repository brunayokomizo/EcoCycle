using EcoCycle.Api.Data;
using EcoCycle.Api.Models;
using EcoCycle.Api.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EcoCycle.Api.Services;

public sealed class EcoCycleService(EcoCycleDbContext db)
{
    public async Task<PagedResponse<PontoColetaResponse>> ListPontosAsync(
        int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.PontosColeta.AsNoTracking().OrderBy(x => x.Id);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new PontoColetaResponse(
                x.Id,
                x.Nome,
                x.Localizacao,
                x.CapacidadeMaximaKg,
                x.VolumeAcumuladoKg,
                x.VolumeAcumuladoKg * 100m / x.CapacidadeMaximaKg,
                x.Ativo))
            .ToListAsync(cancellationToken);
        return Pagination.Create(items, page, pageSize, total);
    }

    public async Task<ServiceResult<PontoColetaResponse>> CreatePontoAsync(
        CriarPontoColetaRequest request, CancellationToken cancellationToken)
    {
        var nome = request.Nome.Trim();
        if (await db.PontosColeta.AnyAsync(x => x.Nome == nome, cancellationToken))
        {
            return ServiceResult<PontoColetaResponse>.Failure(ServiceError.Conflict);
        }

        var entity = new PontoColeta
        {
            Nome = nome,
            Localizacao = request.Localizacao.Trim(),
            CapacidadeMaximaKg = request.CapacidadeMaximaKg,
            Ativo = true
        };
        db.PontosColeta.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult<PontoColetaResponse>.Success(ToResponse(entity));
    }

    public async Task<PagedResponse<TipoResiduoResponse>> ListTiposAsync(
        int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.TiposResiduo.AsNoTracking().OrderBy(x => x.Id);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new TipoResiduoResponse(x.Id, x.Nome, x.FatorCarbonoEvitadoKg, x.Classificacao))
            .ToListAsync(cancellationToken);
        return Pagination.Create(items, page, pageSize, total);
    }

    public async Task<ServiceResult<TipoResiduoResponse>> CreateTipoAsync(
        CriarTipoResiduoRequest request, CancellationToken cancellationToken)
    {
        var nome = request.Nome.Trim();
        if (await db.TiposResiduo.AnyAsync(x => x.Nome == nome, cancellationToken))
        {
            return ServiceResult<TipoResiduoResponse>.Failure(ServiceError.Conflict);
        }

        var entity = new TipoResiduo
        {
            Nome = nome,
            FatorCarbonoEvitadoKg = request.FatorCarbonoEvitadoKg,
            Classificacao = request.Classificacao
        };
        db.TiposResiduo.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult<TipoResiduoResponse>.Success(
            new TipoResiduoResponse(entity.Id, entity.Nome, entity.FatorCarbonoEvitadoKg, entity.Classificacao));
    }

    public async Task<PagedResponse<RegistroDescarteResponse>> ListRegistrosAsync(
        int page,
        int pageSize,
        int? pontoColetaId,
        int? tipoResiduoId,
        CancellationToken cancellationToken)
    {
        var query = db.RegistrosDescarte.AsNoTracking();
        if (pontoColetaId is not null)
        {
            query = query.Where(x => x.PontoColetaId == pontoColetaId);
        }
        if (tipoResiduoId is not null)
        {
            query = query.Where(x => x.TipoResiduoId == tipoResiduoId);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.DataUtc).ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new RegistroDescarteResponse(
                x.Id,
                x.PontoColetaId,
                x.PontoColeta.Nome,
                x.TipoResiduoId,
                x.TipoResiduo.Nome,
                x.Setor,
                x.PesoKg,
                x.DataUtc,
                x.PesoKg * x.TipoResiduo.FatorCarbonoEvitadoKg))
            .ToListAsync(cancellationToken);
        return Pagination.Create(items, page, pageSize, total);
    }

    public async Task<ServiceResult<RegistroDescarteResponse>> CreateRegistroAsync(
        CriarRegistroDescarteRequest request, CancellationToken cancellationToken)
    {
        var ponto = await db.PontosColeta.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.PontoColetaId && x.Ativo, cancellationToken);
        if (ponto is null)
        {
            return ServiceResult<RegistroDescarteResponse>.Failure(ServiceError.NotFound);
        }
        var tipo = await db.TiposResiduo.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.TipoResiduoId, cancellationToken);
        if (tipo is null)
        {
            return ServiceResult<RegistroDescarteResponse>.Failure(ServiceError.NotFound);
        }

        var entity = new RegistroDescarte
        {
            PontoColetaId = ponto.Id,
            TipoResiduoId = tipo.Id,
            Setor = request.Setor.Trim(),
            PesoKg = request.PesoKg,
            DataUtc = DateTime.UtcNow
        };
        db.RegistrosDescarte.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult<RegistroDescarteResponse>.Success(new RegistroDescarteResponse(
            entity.Id,
            ponto.Id,
            ponto.Nome,
            tipo.Id,
            tipo.Nome,
            entity.Setor,
            entity.PesoKg,
            entity.DataUtc,
            entity.PesoKg * tipo.FatorCarbonoEvitadoKg));
    }

    public async Task<PagedResponse<AuditoriaDescarteResponse>> ListAuditoriaAsync(
        int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = db.AuditoriaDescartePerigoso.AsNoTracking().OrderByDescending(x => x.DataAuditoriaUtc);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new AuditoriaDescarteResponse(
                x.Id,
                x.RegistroDescarteId,
                x.PontoColetaId,
                x.TipoResiduoId,
                x.Setor,
                x.PesoKg,
                x.DataDescarteUtc,
                x.DataAuditoriaUtc))
            .ToListAsync(cancellationToken);
        return Pagination.Create(items, page, pageSize, total);
    }

    public async Task<PagedResponse<OrdemColetaResponse>> ListOrdensAsync(
        int page, int pageSize, StatusOrdemColeta? status, CancellationToken cancellationToken)
    {
        var query = db.OrdensColeta.AsNoTracking();
        if (status is not null)
        {
            query = query.Where(x => x.Status == status);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.DataSolicitacaoUtc).ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new OrdemColetaResponse(x.Id, x.PontoColetaId, x.PontoColeta.Nome, x.DataSolicitacaoUtc, x.Status))
            .ToListAsync(cancellationToken);
        return Pagination.Create(items, page, pageSize, total);
    }

    public async Task<ServiceResult<OrdemColetaResponse>> UpdateOrderStatusAsync(
        int id, StatusOrdemColeta nextStatus, CancellationToken cancellationToken)
    {
        var order = await db.OrdensColeta.Include(x => x.PontoColeta)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (order is null)
        {
            return ServiceResult<OrdemColetaResponse>.Failure(ServiceError.NotFound);
        }
        if (!IsValidTransition(order.Status, nextStatus))
        {
            return ServiceResult<OrdemColetaResponse>.Failure(ServiceError.Conflict);
        }

        order.Status = nextStatus;
        await db.SaveChangesAsync(cancellationToken);
        return ServiceResult<OrdemColetaResponse>.Success(new OrdemColetaResponse(
            order.Id, order.PontoColetaId, order.PontoColeta.Nome, order.DataSolicitacaoUtc, order.Status));
    }

    public async Task<ServiceResult<IndicadoresSustentabilidadeResponse>> GetIndicadoresAsync(
        DateTimeOffset? inicioUtc,
        DateTimeOffset? fimUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        if (inicioUtc.HasValue && fimUtc.HasValue && inicioUtc.Value > fimUtc.Value)
        {
            return ServiceResult<IndicadoresSustentabilidadeResponse>.Failure(ServiceError.InvalidRange);
        }

        var query = db.RegistrosDescarte.AsNoTracking();
        if (inicioUtc.HasValue)
        {
            query = query.Where(x => x.DataUtc >= inicioUtc.Value.UtcDateTime);
        }
        if (fimUtc.HasValue)
        {
            query = query.Where(x => x.DataUtc <= fimUtc.Value.UtcDateTime);
        }

        var totaisPorTipo = query
            .GroupBy(x => new { x.TipoResiduo.Nome, x.TipoResiduo.FatorCarbonoEvitadoKg })
            .Select(group => new
            {
                group.Key.Nome,
                group.Key.FatorCarbonoEvitadoKg,
                PesoTotalKg = group.Sum(x => x.PesoKg)
            })
            .OrderBy(x => x.Nome)
            .ThenBy(x => x.FatorCarbonoEvitadoKg);
        var totalTipos = await totaisPorTipo.CountAsync(cancellationToken);
        var itemsPorTipo = await totaisPorTipo
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        var porTipo = itemsPorTipo.Select(x => new IndicadorResiduoResponse(
            x.Nome,
            x.PesoTotalKg,
            x.PesoTotalKg * x.FatorCarbonoEvitadoKg)).ToList();
        var response = new IndicadoresSustentabilidadeResponse(
            await query.SumAsync(x => (decimal?)x.PesoKg, cancellationToken) ?? 0m,
            await query.SumAsync(x => (decimal?)(x.PesoKg * x.TipoResiduo.FatorCarbonoEvitadoKg), cancellationToken) ?? 0m,
            await query.CountAsync(cancellationToken),
            Pagination.Create(porTipo, page, pageSize, totalTipos));
        return ServiceResult<IndicadoresSustentabilidadeResponse>.Success(response);
    }

    private static PontoColetaResponse ToResponse(PontoColeta x) =>
        new(x.Id, x.Nome, x.Localizacao, x.CapacidadeMaximaKg, x.VolumeAcumuladoKg, 0, x.Ativo);

    private static bool IsValidTransition(StatusOrdemColeta current, StatusOrdemColeta next) =>
        current == next ||
        (current == StatusOrdemColeta.PENDENTE &&
         next is StatusOrdemColeta.EM_ANDAMENTO or StatusOrdemColeta.CONCLUIDO) ||
        (current == StatusOrdemColeta.EM_ANDAMENTO && next == StatusOrdemColeta.CONCLUIDO);
}
