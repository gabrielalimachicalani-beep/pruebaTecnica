using Microsoft.AspNetCore.Diagnostics;
using PruebaTecnica.Api.Models;
using PruebaTecnica.Application.Exceptions;
using PruebaTecnica.Domain.Exceptions;

namespace PruebaTecnica.Api.Handlers;

/// <summary>
/// Punto único donde se convierten las excepciones en respuestas HTTP:
/// reglas de negocio incumplidas -> 400, fuente de tipo de cambio caída -> 503, cualquier otra -> 500.
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // El cliente cerró la conexión: no hay a quién responder ni nada que registrar como error.
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            return true;

        var (estado, mensaje) = exception switch
        {
            DomainException e => (StatusCodes.Status400BadRequest, e.Message),
            TipoCambioNoDisponibleException e => (StatusCodes.Status503ServiceUnavailable, e.Message),
            _ => (StatusCodes.Status500InternalServerError,
                  "Ocurrió un error inesperado. Intenta nuevamente más tarde.")
        };

        if (estado >= StatusCodes.Status500InternalServerError)
            _logger.LogError(exception, "Error al procesar {Metodo} {Ruta}",
                httpContext.Request.Method, httpContext.Request.Path);
        else
            _logger.LogWarning("Solicitud rechazada: {Mensaje}", mensaje);

        httpContext.Response.StatusCode = estado;
        await httpContext.Response.WriteAsJsonAsync(new ErrorResponse(mensaje), cancellationToken);

        return true;
    }
}