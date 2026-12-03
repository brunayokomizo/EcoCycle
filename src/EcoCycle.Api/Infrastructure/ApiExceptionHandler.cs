using System.Diagnostics;
using EcoCycle.Api.ViewModels;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EcoCycle.Api.Infrastructure;

public sealed class ApiExceptionHandler(
    ILogger<ApiExceptionHandler> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is DbUpdateException updateException &&
            FindSqlException(updateException)?.Number == 51001)
        {
            var conflict = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Capacidade do ponto excedida",
                Detail = "O descarte não foi registrado porque o ponto de coleta não tem capacidade disponível."
            };
            conflict.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;
            httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
            await problemDetailsService.WriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = conflict
            });
            return true;
        }

        logger.LogError(exception, "Erro não tratado ao processar {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
        return false;
    }

    private static SqlException? FindSqlException(Exception? exception)
    {
        while (exception is not null)
        {
            if (exception is SqlException sqlException)
            {
                return sqlException;
            }

            exception = exception.InnerException;
        }

        return null;
    }
}
