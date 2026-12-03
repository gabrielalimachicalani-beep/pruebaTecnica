using PruebaTecnica.Application.Dtos;

namespace PruebaTecnica.Application.Interfaces;

public interface IBalanceService
{
    Task<BalanceResponse> ObtenerBalanceAsync(
        ObtenerBalanceRequest request, CancellationToken cancellationToken = default);
}