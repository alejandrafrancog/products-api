using System.Diagnostics;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ProductsApi.Application.Abstractions.Messaging;
using ProductsApi.Application.Common;
using ProductsApi.Domain;

namespace ProductsApi.Application.Behaviors;

/// <summary>
/// Traza command/query en Debug. El resumen HTTP y los errores se registran en el middleware y el
/// manejador global, asi cada evento se emite una sola vez y en el nivel correcto.
/// </summary>
internal sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var nombre = typeof(TRequest).Name;
        var inicio = Stopwatch.GetTimestamp();
        logger.LogDebug("Ejecutando {Request}", nombre);

        try
        {
            var response = await next();
            logger.LogDebug("{Request} completado en {ElapsedMs:N1} ms", nombre,
                Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            return response;
        }
        catch (Exception ex) when (ex is ValidationException or DomainException or NotFoundException)
        {
            logger.LogDebug("{Request} rechazado en {ElapsedMs:N1} ms: {Reason}", nombre,
                Stopwatch.GetElapsedTime(inicio).TotalMilliseconds, ex.Message);
            throw;
        }
        catch (Exception)
        {
            logger.LogDebug("{Request} fallo en {ElapsedMs:N1} ms (detalle en el manejador global)", nombre,
                Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
            throw;
        }
    }
}
