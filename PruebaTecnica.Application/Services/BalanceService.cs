using PruebaTecnica.Application.Dtos;
using PruebaTecnica.Application.Exceptions;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Domain.Enums;
using PruebaTecnica.Domain.Exceptions;

namespace PruebaTecnica.Application.Services;

public class BalanceService : IBalanceService
{
    private readonly IIngresoRepository _repository;
    private readonly ITipoCambioService _tipoCambio;

    public BalanceService(IIngresoRepository repository, ITipoCambioService tipoCambio)
    {
        _repository = repository;
        _tipoCambio = tipoCambio;
    }

    public async Task<BalanceResponse> ObtenerBalanceAsync(
        ObtenerBalanceRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.UsuarioId))
            throw new DomainException("El usuario es obligatorio.");
        if (request.Desde == default)
            throw new DomainException("La fecha de inicio del período es obligatoria.");
        if (request.Hasta == default)
            throw new DomainException("La fecha de fin del período es obligatoria.");
        if (request.Desde > request.Hasta)
            throw new DomainException("La fecha de inicio no puede ser posterior a la fecha de fin.");
        if (!Enum.IsDefined(request.Moneda))
            throw new DomainException("La moneda solo puede ser Bolivianos o Dolares.");

        var usuario = request.UsuarioId.Trim().ToLowerInvariant();
        var ingresos = await _repository.ObtenerPorRangoAsync(usuario, request.Desde, request.Hasta);

        var totalBob = ingresos.Where(i => i.Moneda == Moneda.Bolivianos).Sum(i => i.Monto);
        var totalUsd = ingresos.Where(i => i.Moneda == Moneda.Dolares).Sum(i => i.Monto);

        var enBolivianos = request.Moneda == Moneda.Bolivianos;
        var hayQueConvertir = enBolivianos ? totalUsd > 0 : totalBob > 0;

        TipoCambioResponse? tipoCambio = null;
        if (hayQueConvertir)
        {
            tipoCambio = await _tipoCambio.ObtenerUsdBobAsync(cancellationToken);

            if (tipoCambio.Tasa <= 0)
                throw new TipoCambioNoDisponibleException("El tipo de cambio obtenido no es válido.");
        }

        decimal sumaDirecta;
        decimal sumaConvertida;

        if (enBolivianos)
        {
            sumaDirecta = totalBob;
            sumaConvertida = tipoCambio is null ? 0m : totalUsd * tipoCambio.Tasa;
        }
        else
        {
            sumaDirecta = totalUsd;
            sumaConvertida = tipoCambio is null ? 0m : totalBob / tipoCambio.Tasa;
        }

        sumaDirecta = Redondear(sumaDirecta);
        sumaConvertida = Redondear(sumaConvertida);

        return new BalanceResponse(
            usuario,
            request.Desde,
            request.Hasta,
            request.Moneda,
            ingresos.Count,
            sumaDirecta,
            sumaConvertida,
            tipoCambio?.Tasa,
            tipoCambio?.FechaActualizacion,
            sumaDirecta + sumaConvertida);
    }

    private static decimal Redondear(decimal valor) =>
        Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}