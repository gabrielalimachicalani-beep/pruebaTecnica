using PruebaTecnica.Application.Dtos;

namespace PruebaTecnica.Application.Interfaces;

public interface ITipoCambioService
{
    Task<TipoCambioResponse> ObtenerUsdBobAsync(CancellationToken cancellationToken = default);
}