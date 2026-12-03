using PruebaTecnica.Application.Dtos;

namespace PruebaTecnica.Application.Interfaces;

public interface ITipoCambioProvider
{
    Task<TipoCambioResponse> ObtenerTipoCambioAsync(
        string monedaBase, string monedaDestino, CancellationToken cancellationToken = default);
}