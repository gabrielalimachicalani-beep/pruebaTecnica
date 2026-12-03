using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Interfaces;

namespace PruebaTecnica.Application.Services;

public class TipoCambioService : ITipoCambioService
{
    private readonly ITipoCambioProvider _provider;

    public TipoCambioService(ITipoCambioProvider provider) => _provider = provider;

    public Task<TipoCambioResponse> ObtenerUsdBobAsync(CancellationToken cancellationToken = default) =>
        _provider.ObtenerTipoCambioAsync("USD", "BOB", cancellationToken);
}